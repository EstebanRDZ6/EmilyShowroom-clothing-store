import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_client.dart';

class SalesPoint {
  const SalesPoint({required this.label, required this.value});
  final String label;
  final double value;

  factory SalesPoint.fromJson(Map<String, dynamic> json) => SalesPoint(
    label: json['label'] as String? ?? '',
    value: (json['value'] as num? ?? 0).toDouble(),
  );
}

class TopProductModel {
  const TopProductModel({
    required this.name,
    required this.unitsSold,
    required this.revenue,
  });
  final String name;
  final int unitsSold;
  final double revenue;

  factory TopProductModel.fromJson(Map<String, dynamic> json) =>
      TopProductModel(
        name: json['name'] as String? ?? '',
        unitsSold: (json['unitsSold'] as num? ?? 0).toInt(),
        revenue: (json['revenue'] as num? ?? 0).toDouble(),
      );
}

class OrderOverview {
  const OrderOverview({
    required this.id,
    required this.customerName,
    required this.status,
    required this.total,
  });

  final String id;
  final String customerName;
  final String status;
  final double total;

  factory OrderOverview.fromJson(Map<String, dynamic> json) => OrderOverview(
    id: json['id'].toString(),
    customerName: json['customerName'] as String? ?? '',
    status: json['status'] as String? ?? '',
    total: (json['total'] as num? ?? 0).toDouble(),
  );
}

class AdminDashboardModel {
  const AdminDashboardModel({
    required this.totalSales,
    required this.totalProducts,
    required this.totalOrders,
    required this.totalCustomers,
    required this.monthlyRevenue,
    required this.monthlyRevenueTrend,
    required this.topProducts,
    required this.recentOrders,
  });

  final double totalSales;
  final int totalProducts;
  final int totalOrders;
  final int totalCustomers;
  final double monthlyRevenue;
  final List<SalesPoint> monthlyRevenueTrend;
  final List<TopProductModel> topProducts;
  final List<OrderOverview> recentOrders;

  factory AdminDashboardModel.fromJson(
    Map<String, dynamic> json,
  ) => AdminDashboardModel(
    totalSales: (json['totalSales'] as num? ?? 0).toDouble(),
    totalProducts: (json['totalProducts'] as num? ?? 0).toInt(),
    totalOrders: (json['totalOrders'] as num? ?? 0).toInt(),
    totalCustomers: (json['totalCustomers'] as num? ?? 0).toInt(),
    monthlyRevenue: (json['monthlyRevenue'] as num? ?? 0).toDouble(),
    monthlyRevenueTrend: ((json['monthlyRevenueTrend'] as List<dynamic>? ?? [])
        .map((item) => SalesPoint.fromJson(item as Map<String, dynamic>))
        .toList()),
    topProducts: ((json['topProducts'] as List<dynamic>? ?? [])
        .map((item) => TopProductModel.fromJson(item as Map<String, dynamic>))
        .toList()),
    recentOrders: ((json['recentOrders'] as List<dynamic>? ?? [])
        .map((item) => OrderOverview.fromJson(item as Map<String, dynamic>))
        .toList()),
  );
}

class AdminRepository {
  AdminRepository(this._dio);

  final Dio _dio;

  Future<AdminDashboardModel> fetchDashboard() async {
    final response = await _dio.get('/Analytics/dashboard');
    return AdminDashboardModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<List<OrderOverview>> fetchOrders() async {
    final response = await _dio.get('/Orders');
    final data = response.data as List<dynamic>? ?? [];
    return data
        .map((item) => OrderOverview.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<void> updateOrderStatus(String orderId, String status) async {
    final response = await _dio.patch(
      '/Orders/$orderId/status',
      data: {'status': status},
    );
    if ((response.statusCode ?? 500) >= 400) {
      throw Exception(response.data.toString());
    }
  }
}

final adminRepositoryProvider = Provider<AdminRepository>((ref) {
  return AdminRepository(ref.watch(apiClientProvider));
});

final adminDashboardProvider = FutureProvider<AdminDashboardModel>((ref) {
  return ref.watch(adminRepositoryProvider).fetchDashboard();
});

final ordersOverviewProvider = FutureProvider<List<OrderOverview>>((ref) {
  return ref.watch(adminRepositoryProvider).fetchOrders();
});
