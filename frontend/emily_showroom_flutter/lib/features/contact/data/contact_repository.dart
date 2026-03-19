import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_client.dart';

class ContactRepository {
  ContactRepository(this._dio);

  final Dio _dio;

  Future<void> sendMessage({
    required String name,
    required String email,
    required String phone,
    required String message,
  }) async {
    final response = await _dio.post(
      '/Contact',
      data: {'name': name, 'email': email, 'phone': phone, 'message': message},
    );

    if ((response.statusCode ?? 500) >= 400) {
      throw Exception(response.data.toString());
    }
  }
}

final contactRepositoryProvider = Provider<ContactRepository>((ref) {
  return ContactRepository(ref.watch(apiClientProvider));
});
