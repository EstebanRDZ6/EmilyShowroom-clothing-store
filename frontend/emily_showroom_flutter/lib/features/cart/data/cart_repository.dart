import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../auth/data/auth_repository.dart';
import '../../../core/network/api_client.dart';

class CartItemModel {
  const CartItemModel({
    required this.id,
    required this.productId,
    required this.productName,
    required this.imageUrl,
    required this.unitPrice,
    required this.quantity,
  });

  final String id;
  final String productId;
  final String productName;
  final String imageUrl;
  final double unitPrice;
  final int quantity;

  double get total => unitPrice * quantity;

  factory CartItemModel.fromJson(Map<String, dynamic> json) => CartItemModel(
    id: json['id'].toString(),
    productId: json['productId'].toString(),
    productName: json['productName'] as String? ?? '',
    imageUrl: json['imageUrl'] as String? ?? '',
    unitPrice: (json['unitPrice'] as num? ?? 0).toDouble(),
    quantity: (json['quantity'] as num? ?? 0).toInt(),
  );
}

class CartModel {
  const CartModel({
    required this.id,
    required this.customerId,
    required this.items,
    required this.total,
  });

  final String id;
  final String customerId;
  final List<CartItemModel> items;
  final double total;

  factory CartModel.fromJson(Map<String, dynamic> json) => CartModel(
    id: json['id'].toString(),
    customerId: json['customerId'].toString(),
    items: ((json['items'] as List<dynamic>? ?? [])
        .map((item) => CartItemModel.fromJson(item as Map<String, dynamic>))
        .toList()),
    total: (json['total'] as num? ?? 0).toDouble(),
  );
}

class OrderSummaryModel {
  const OrderSummaryModel({
    required this.id,
    required this.status,
    required this.total,
  });

  final String id;
  final String status;
  final double total;

  factory OrderSummaryModel.fromJson(Map<String, dynamic> json) =>
      OrderSummaryModel(
        id: json['id'].toString(),
        status: json['status'] as String? ?? '',
        total: (json['total'] as num? ?? 0).toDouble(),
      );
}

class CartRepository {
  CartRepository(this._dio, this._ref);

  final Dio _dio;
  final Ref _ref;

  String _customerId() {
    final session = _ref.read(authControllerProvider).valueOrNull;
    final customerId = session?.customerId;
    if (customerId == null || customerId.isEmpty) {
      throw Exception('Customer session required.');
    }
    return customerId;
  }

  Future<CartModel> fetchCart() async {
    final customerId = _customerId();
    final response = await _dio.get('/customers/$customerId/cart');
    return CartModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<CartModel> addItem(String productId) async {
    final customerId = _customerId();
    final response = await _dio.post(
      '/customers/$customerId/cart/items',
      data: {'productId': productId, 'quantity': 1},
    );
    return CartModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<CartModel> updateItem(String cartItemId, int quantity) async {
    final customerId = _customerId();
    final response = await _dio.put(
      '/customers/$customerId/cart/items/$cartItemId',
      data: {'quantity': quantity},
    );
    return CartModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<void> removeItem(String cartItemId) async {
    final customerId = _customerId();
    await _dio.delete('/customers/$customerId/cart/items/$cartItemId');
  }

  Future<OrderSummaryModel> checkout() async {
    final customerId = _customerId();
    final response = await _dio.post('/customers/$customerId/cart/checkout');
    return OrderSummaryModel.fromJson(response.data as Map<String, dynamic>);
  }
}

final cartRepositoryProvider = Provider<CartRepository>((ref) {
  return CartRepository(ref.watch(apiClientProvider), ref);
});

class CartController extends AsyncNotifier<CartModel?> {
  @override
  Future<CartModel?> build() async {
    final session = ref.watch(authControllerProvider).valueOrNull;
    if (session?.customerId == null) {
      return null;
    }
    return ref.read(cartRepositoryProvider).fetchCart();
  }

  Future<void> refreshCart() async {
    state = const AsyncLoading();
    state = await AsyncValue.guard(
      () => ref.read(cartRepositoryProvider).fetchCart(),
    );
  }

  Future<void> addItem(String productId) async {
    state = await AsyncValue.guard(
      () => ref.read(cartRepositoryProvider).addItem(productId),
    );
  }

  Future<void> updateQuantity(String itemId, int quantity) async {
    state = await AsyncValue.guard(
      () => ref.read(cartRepositoryProvider).updateItem(itemId, quantity),
    );
  }

  Future<void> removeItem(String itemId) async {
    await ref.read(cartRepositoryProvider).removeItem(itemId);
    await refreshCart();
  }
}

final cartControllerProvider =
    AsyncNotifierProvider<CartController, CartModel?>(CartController.new);
