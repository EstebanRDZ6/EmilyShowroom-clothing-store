import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../config/app_config.dart';
import '../storage/token_storage.dart';

final apiClientProvider = Provider<Dio>((ref) {
  final storage = ref.watch(tokenStorageProvider);

  final dio = Dio(
    BaseOptions(
      baseUrl: AppConfig.apiBaseUrl,
      headers: {'Content-Type': 'application/json'},
      validateStatus: (status) => status != null && status < 500,
    ),
  );

  final refreshDio = Dio(
    BaseOptions(
      baseUrl: AppConfig.apiBaseUrl,
      headers: {'Content-Type': 'application/json'},
      validateStatus: (status) => status != null && status < 500,
    ),
  );

  dio.interceptors.add(
    QueuedInterceptorsWrapper(
      onRequest: (options, handler) async {
        final session = await storage.readSession();
        final token = session['token'];
        if (token != null && token.isNotEmpty) {
          options.headers['Authorization'] = 'Bearer $token';
        }

        handler.next(options);
      },
      onError: (error, handler) async {
        final path = error.requestOptions.path.toLowerCase();
        final isAuthenticationEndpoint =
            path.contains('/auth/login') ||
            path.contains('/auth/register') ||
            path.contains('/auth/refresh') ||
            path.contains('/auth/revoke');

        if (error.response?.statusCode != 401 ||
            isAuthenticationEndpoint ||
            error.requestOptions.extra['retried'] == true) {
          handler.next(error);
          return;
        }

        final session = await storage.readSession();
        final refreshToken = session['refreshToken'];
        if (refreshToken == null || refreshToken.isEmpty) {
          await storage.clear();
          handler.next(error);
          return;
        }

        try {
          final refreshResponse = await refreshDio.post(
            '/Auth/refresh',
            data: {'refreshToken': refreshToken},
          );

          if ((refreshResponse.statusCode ?? 500) >= 400) {
            await storage.clear();
            handler.next(error);
            return;
          }

          final payload = refreshResponse.data as Map<String, dynamic>;
          await storage.saveSession(
            token: payload['token'] as String? ?? '',
            refreshToken: payload['refreshToken'] as String? ?? '',
            userId: payload['userId']?.toString() ?? session['userId'] ?? '',
            customerId:
                payload['customerId']?.toString() ?? session['customerId'],
            role: payload['role'] as String? ?? session['role'] ?? 'Customer',
            fullName:
                payload['fullName'] as String? ?? session['fullName'] ?? '',
            email: payload['email'] as String? ?? session['email'] ?? '',
          );

          final retriedRequest = error.requestOptions.copyWith(
            headers: {
              ...error.requestOptions.headers,
              'Authorization': 'Bearer ${payload['token']}',
            },
            extra: {...error.requestOptions.extra, 'retried': true},
          );

          final response = await dio.fetch<dynamic>(retriedRequest);
          handler.resolve(response);
          return;
        } catch (_) {
          await storage.clear();
        }

        handler.next(error);
      },
    ),
  );

  dio.interceptors.add(LogInterceptor(requestBody: true, responseBody: true));

  return dio;
});
