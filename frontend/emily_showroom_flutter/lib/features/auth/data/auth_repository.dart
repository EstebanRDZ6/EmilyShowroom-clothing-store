import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/config/app_config.dart';
import '../../../core/network/api_client.dart';
import '../../../core/storage/token_storage.dart';

class SessionUser {
  const SessionUser({
    required this.userId,
    required this.role,
    required this.fullName,
    required this.email,
    required this.token,
    required this.refreshToken,
    this.customerId,
  });

  final String userId;
  final String? customerId;
  final String role;
  final String fullName;
  final String email;
  final String token;
  final String refreshToken;

  bool get isAdmin => role.toLowerCase() == 'admin';
}

class AuthRepository {
  AuthRepository(this._dio, this._storage);

  final Dio _dio;
  final TokenStorage _storage;

  Future<SessionUser?> restore() async {
    final session = await _storage.readSession();
    final token = session['token'];
    final userId = session['userId'];
    final role = session['role'];
    final fullName = session['fullName'];
    final email = session['email'];
    final refreshToken = session['refreshToken'];

    if ([
      token,
      refreshToken,
      userId,
      role,
      fullName,
      email,
    ].any((item) => item == null || item.isEmpty)) {
      return null;
    }

    return SessionUser(
      userId: userId!,
      customerId: session['customerId'],
      role: role!,
      fullName: fullName!,
      email: email!,
      token: token!,
      refreshToken: refreshToken!,
    );
  }

  Future<SessionUser> login(String email, String password) async {
    final response = await _dio.post(
      '/Auth/login',
      data: {'email': email, 'password': password},
    );
    return _saveAndMap(response.data as Map<String, dynamic>);
  }

  Future<SessionUser> register(
    String fullName,
    String email,
    String password,
  ) async {
    final response = await _dio.post(
      '/Auth/register',
      data: {'fullName': fullName, 'email': email, 'password': password},
    );
    return _saveAndMap(response.data as Map<String, dynamic>);
  }

  Future<void> logout() async {
    final session = await _storage.readSession();
    final refreshToken = session['refreshToken'];

    try {
      if (refreshToken != null && refreshToken.isNotEmpty) {
        await _dio.post('/Auth/revoke', data: {'refreshToken': refreshToken});
      }
    } finally {
      await _storage.clear();
    }
  }

  Future<SessionUser> _saveAndMap(Map<String, dynamic> json) async {
    final session = SessionUser(
      userId: json['userId'].toString(),
      customerId: json['customerId']?.toString(),
      role: json['role'] as String? ?? 'Customer',
      fullName: json['fullName'] as String? ?? '',
      email: json['email'] as String? ?? '',
      token: json['token'] as String? ?? '',
      refreshToken: json['refreshToken'] as String? ?? '',
    );

    await _storage.saveSession(
      token: session.token,
      refreshToken: session.refreshToken,
      userId: session.userId,
      customerId: session.customerId,
      role: session.role,
      fullName: session.fullName,
      email: session.email,
    );

    return session;
  }
}

final authRepositoryProvider = Provider<AuthRepository>((ref) {
  return AuthRepository(
    ref.watch(apiClientProvider),
    ref.watch(tokenStorageProvider),
  );
});

class AuthController extends AsyncNotifier<SessionUser?> {
  @override
  Future<SessionUser?> build() {
    return ref.read(authRepositoryProvider).restore();
  }

  Future<void> login({required String email, required String password}) async {
    state = const AsyncLoading();
    state = await AsyncValue.guard(
      () => ref.read(authRepositoryProvider).login(email, password),
    );
  }

  Future<void> register({
    required String fullName,
    required String email,
    required String password,
  }) async {
    state = const AsyncLoading();
    state = await AsyncValue.guard(
      () =>
          ref.read(authRepositoryProvider).register(fullName, email, password),
    );
  }

  Future<void> logout() async {
    await ref.read(authRepositoryProvider).logout();
    state = const AsyncData(null);
  }
}

final authControllerProvider =
    AsyncNotifierProvider<AuthController, SessionUser?>(AuthController.new);

final demoCredentialsProvider = Provider<List<Map<String, String>>>(
  (ref) => AppConfig.showDemoCredentials
      ? [
          {
            'label': 'Admin',
            'email': AppConfig.adminEmail,
            'password': AppConfig.adminPassword,
          },
          {
            'label': 'Customer',
            'email': AppConfig.customerEmail,
            'password': AppConfig.customerPassword,
          },
        ]
      : const [],
);
