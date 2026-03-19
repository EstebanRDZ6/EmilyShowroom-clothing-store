import 'package:dio/dio.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../core/network/api_client.dart';

class OpportunityModel {
  const OpportunityModel({
    required this.id,
    required this.customerName,
    required this.title,
    required this.estimatedValue,
    required this.stage,
    required this.notes,
  });

  final String id;
  final String customerName;
  final String title;
  final double estimatedValue;
  final String stage;
  final String notes;

  factory OpportunityModel.fromJson(Map<String, dynamic> json) =>
      OpportunityModel(
        id: json['id'].toString(),
        customerName: json['customerName'] as String? ?? '',
        title: json['title'] as String? ?? '',
        estimatedValue: (json['estimatedValue'] as num? ?? 0).toDouble(),
        stage: json['stage'] as String? ?? '',
        notes: json['notes'] as String? ?? '',
      );
}

class CrmDashboardModel {
  const CrmDashboardModel({
    required this.totalCustomers,
    required this.activeOpportunities,
    required this.projectedSalesVolume,
    required this.pipeline,
  });

  final int totalCustomers;
  final int activeOpportunities;
  final double projectedSalesVolume;
  final List<OpportunityModel> pipeline;

  factory CrmDashboardModel.fromJson(Map<String, dynamic> json) =>
      CrmDashboardModel(
        totalCustomers: (json['totalCustomers'] as num? ?? 0).toInt(),
        activeOpportunities: (json['activeOpportunities'] as num? ?? 0).toInt(),
        projectedSalesVolume: (json['projectedSalesVolume'] as num? ?? 0)
            .toDouble(),
        pipeline: ((json['pipeline'] as List<dynamic>? ?? [])
            .map(
              (item) => OpportunityModel.fromJson(item as Map<String, dynamic>),
            )
            .toList()),
      );
}

class CrmRepository {
  CrmRepository(this._dio);

  final Dio _dio;

  Future<CrmDashboardModel> fetchDashboard() async {
    final response = await _dio.get('/Crm/dashboard');
    return CrmDashboardModel.fromJson(response.data as Map<String, dynamic>);
  }

  Future<void> updateStage(String opportunityId, String stage) async {
    final response = await _dio.patch(
      '/Crm/opportunities/$opportunityId/stage',
      data: {'stage': stage},
    );
    if ((response.statusCode ?? 500) >= 400) {
      throw Exception(response.data.toString());
    }
  }
}

final crmRepositoryProvider = Provider<CrmRepository>((ref) {
  return CrmRepository(ref.watch(apiClientProvider));
});

final crmDashboardProvider = FutureProvider<CrmDashboardModel>((ref) {
  return ref.watch(crmRepositoryProvider).fetchDashboard();
});
