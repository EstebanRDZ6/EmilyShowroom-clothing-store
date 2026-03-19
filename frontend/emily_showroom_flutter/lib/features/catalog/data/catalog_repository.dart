import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_client.dart';

class CategoryModel {
  const CategoryModel({
    required this.id,
    required this.name,
    required this.slug,
    required this.description,
  });

  final String id;
  final String name;
  final String slug;
  final String description;

  factory CategoryModel.fromJson(Map<String, dynamic> json) => CategoryModel(
    id: json['id'].toString(),
    name: json['name'] as String? ?? '',
    slug: json['slug'] as String? ?? '',
    description: json['description'] as String? ?? '',
  );
}

class ProductModel {
  const ProductModel({
    required this.id,
    required this.categoryId,
    required this.categoryName,
    required this.name,
    required this.shortDescription,
    required this.description,
    required this.price,
    required this.stock,
    required this.imageUrl,
    required this.isFeatured,
    required this.salesCount,
  });

  final String id;
  final String categoryId;
  final String categoryName;
  final String name;
  final String shortDescription;
  final String description;
  final double price;
  final int stock;
  final String imageUrl;
  final bool isFeatured;
  final int salesCount;

  factory ProductModel.fromJson(Map<String, dynamic> json) => ProductModel(
    id: json['id'].toString(),
    categoryId: json['categoryId'].toString(),
    categoryName: json['categoryName'] as String? ?? '',
    name: json['name'] as String? ?? '',
    shortDescription: json['shortDescription'] as String? ?? '',
    description: json['description'] as String? ?? '',
    price: _asDouble(json['price']),
    stock: (json['stock'] as num? ?? 0).toInt(),
    imageUrl: json['imageUrl'] as String? ?? '',
    isFeatured: json['isFeatured'] as bool? ?? false,
    salesCount: (json['salesCount'] as num? ?? 0).toInt(),
  );
}

class CatalogRepository {
  CatalogRepository(this._dio);

  final Dio _dio;

  Future<List<ProductModel>> fetchCatalog() async {
    final response = await _dio.get('/Products');
    return _parseProducts(response.data);
  }

  Future<List<ProductModel>> fetchFeatured() async {
    final response = await _dio.get('/Products/featured');
    return _parseProducts(response.data);
  }

  Future<List<CategoryModel>> fetchCategories() async {
    final response = await _dio.get('/Products/categories');
    final data = response.data as List<dynamic>? ?? [];
    return data
        .map((item) => CategoryModel.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<ProductModel> fetchById(String productId) async {
    final response = await _dio.get('/Products/$productId');
    return ProductModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<void> createProduct(Map<String, dynamic> payload) async {
    final response = await _dio.post('/Products', data: payload);
    _throwIfNeeded(response);
  }

  Future<void> updateProduct(
    String productId,
    Map<String, dynamic> payload,
  ) async {
    final response = await _dio.put('/Products/$productId', data: payload);
    _throwIfNeeded(response);
  }

  Future<void> deleteProduct(String productId) async {
    final response = await _dio.delete('/Products/$productId');
    _throwIfNeeded(response);
  }

  List<ProductModel> _parseProducts(dynamic payload) {
    final data = payload as List<dynamic>? ?? [];
    return data
        .map((item) => ProductModel.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  void _throwIfNeeded(Response<dynamic> response) {
    if ((response.statusCode ?? 500) >= 400) {
      throw Exception(response.data.toString());
    }
  }
}

double _asDouble(dynamic value) => (value as num? ?? 0).toDouble();

final catalogRepositoryProvider = Provider<CatalogRepository>((ref) {
  return CatalogRepository(ref.watch(apiClientProvider));
});

final catalogProvider = FutureProvider<List<ProductModel>>((ref) {
  return ref.watch(catalogRepositoryProvider).fetchCatalog();
});

final featuredProductsProvider = FutureProvider<List<ProductModel>>((ref) {
  return ref.watch(catalogRepositoryProvider).fetchFeatured();
});

final categoriesProvider = FutureProvider<List<CategoryModel>>((ref) {
  return ref.watch(catalogRepositoryProvider).fetchCategories();
});

final productDetailProvider = FutureProvider.family<ProductModel, String>((
  ref,
  productId,
) {
  return ref.watch(catalogRepositoryProvider).fetchById(productId);
});
