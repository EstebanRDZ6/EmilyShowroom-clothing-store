import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'package:shared_preferences/shared_preferences.dart';

class TokenStorage {
  static const _tokenKey = 'auth_token';
  static const _refreshTokenKey = 'refresh_token';
  static const _userIdKey = 'user_id';
  static const _customerIdKey = 'customer_id';
  static const _roleKey = 'role';
  static const _fullNameKey = 'full_name';
  static const _emailKey = 'email';

  static const FlutterSecureStorage _secureStorage = FlutterSecureStorage(
    aOptions: AndroidOptions(encryptedSharedPreferences: true),
  );

  Future<void> saveSession({
    required String token,
    required String refreshToken,
    required String userId,
    required String? customerId,
    required String role,
    required String fullName,
    required String email,
  }) async {
    final prefs = await SharedPreferences.getInstance();
    await _secureStorage.write(key: _tokenKey, value: token);
    await _secureStorage.write(key: _refreshTokenKey, value: refreshToken);
    await prefs.setString(_userIdKey, userId);
    if (customerId != null) {
      await prefs.setString(_customerIdKey, customerId);
    } else {
      await prefs.remove(_customerIdKey);
    }
    await prefs.setString(_roleKey, role);
    await prefs.setString(_fullNameKey, fullName);
    await prefs.setString(_emailKey, email);
  }

  Future<Map<String, String?>> readSession() async {
    final prefs = await SharedPreferences.getInstance();
    final token = await _secureStorage.read(key: _tokenKey);
    final refreshToken = await _secureStorage.read(key: _refreshTokenKey);

    return {
      'token': token,
      'refreshToken': refreshToken,
      'userId': prefs.getString(_userIdKey),
      'customerId': prefs.getString(_customerIdKey),
      'role': prefs.getString(_roleKey),
      'fullName': prefs.getString(_fullNameKey),
      'email': prefs.getString(_emailKey),
    };
  }

  Future<void> clear() async {
    final prefs = await SharedPreferences.getInstance();
    await _secureStorage.delete(key: _tokenKey);
    await _secureStorage.delete(key: _refreshTokenKey);
    await prefs.remove(_userIdKey);
    await prefs.remove(_customerIdKey);
    await prefs.remove(_roleKey);
    await prefs.remove(_fullNameKey);
    await prefs.remove(_emailKey);
  }
}

final tokenStorageProvider = Provider<TokenStorage>((ref) => TokenStorage());
