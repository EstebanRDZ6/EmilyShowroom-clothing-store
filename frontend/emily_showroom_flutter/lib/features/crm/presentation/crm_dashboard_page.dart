import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/app_localizations.dart';
import '../../auth/data/auth_repository.dart';
import '../../shared/widgets/app_shell.dart';
import '../../shared/widgets/section_heading.dart';
import '../../shared/widgets/stat_card.dart';
import '../data/crm_repository.dart';

class CrmDashboardPage extends ConsumerWidget {
  const CrmDashboardPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final session = ref.watch(authControllerProvider).valueOrNull;
    final localization = AppLocalizations.of(context);

    if (session == null || !session.isAdmin) {
      return AppShell(
        title: localization.text('crm'),
        child: const Center(child: Text('Admin login required.')),
      );
    }

    final crm = ref.watch(crmDashboardProvider);

    return AppShell(
      title: localization.text('crm'),
      child: crm.when(
        data: (data) => Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Wrap(
              spacing: 16,
              runSpacing: 16,
              children: [
                StatCard(
                  label: localization.text('customers'),
                  value: '${data.totalCustomers}',
                ),
                StatCard(
                  label: localization.text('activeOpportunities'),
                  value: '${data.activeOpportunities}',
                ),
                StatCard(
                  label: localization.text('projectedSales'),
                  value: '\$${data.projectedSalesVolume.toStringAsFixed(0)}',
                ),
              ],
            ),
            const SizedBox(height: 32),
            SectionHeading(title: localization.text('pipeline')),
            const SizedBox(height: 16),
            LayoutBuilder(
              builder: (context, constraints) {
                final columnWidth = (constraints.maxWidth / 5) - 14;
                final stages = [
                  'Lead',
                  'Contacted',
                  'Proposal',
                  'Negotiation',
                  'Closed',
                ];
                return Wrap(
                  spacing: 16,
                  runSpacing: 16,
                  children: [
                    for (final stage in stages)
                      Container(
                        width: columnWidth < 220
                            ? constraints.maxWidth
                            : columnWidth,
                        padding: const EdgeInsets.all(16),
                        decoration: BoxDecoration(
                          color: Theme.of(
                            context,
                          ).colorScheme.surfaceContainerHighest,
                          borderRadius: BorderRadius.circular(24),
                        ),
                        child: Column(
                          crossAxisAlignment: CrossAxisAlignment.start,
                          children: [
                            Text(
                              stage,
                              style: Theme.of(context).textTheme.titleLarge,
                            ),
                            const SizedBox(height: 12),
                            for (final item in data.pipeline.where(
                              (entry) => entry.stage == stage,
                            ))
                              Card(
                                margin: const EdgeInsets.only(bottom: 12),
                                child: Padding(
                                  padding: const EdgeInsets.all(14),
                                  child: Column(
                                    crossAxisAlignment:
                                        CrossAxisAlignment.start,
                                    children: [
                                      Text(
                                        item.title,
                                        style: Theme.of(
                                          context,
                                        ).textTheme.titleMedium,
                                      ),
                                      const SizedBox(height: 6),
                                      Text(item.customerName),
                                      const SizedBox(height: 6),
                                      Text(
                                        '\$${item.estimatedValue.toStringAsFixed(0)}',
                                      ),
                                      const SizedBox(height: 10),
                                      DropdownButton<String>(
                                        value: item.stage,
                                        isExpanded: true,
                                        items: stages
                                            .map(
                                              (value) => DropdownMenuItem(
                                                value: value,
                                                child: Text(value),
                                              ),
                                            )
                                            .toList(),
                                        onChanged: (value) async {
                                          if (value == null) return;
                                          await ref
                                              .read(crmRepositoryProvider)
                                              .updateStage(item.id, value);
                                          ref.invalidate(crmDashboardProvider);
                                        },
                                      ),
                                    ],
                                  ),
                                ),
                              ),
                          ],
                        ),
                      ),
                  ],
                );
              },
            ),
          ],
        ),
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stack) => Text(error.toString()),
      ),
    );
  }
}
