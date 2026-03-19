import 'package:fl_chart/fl_chart.dart';
import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/app_localizations.dart';
import '../../auth/data/auth_repository.dart';
import '../../catalog/data/catalog_repository.dart';
import '../../shared/widgets/app_shell.dart';
import '../../shared/widgets/section_heading.dart';
import '../../shared/widgets/stat_card.dart';
import '../data/admin_repository.dart';

class AdminDashboardPage extends ConsumerWidget {
  const AdminDashboardPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final session = ref.watch(authControllerProvider).valueOrNull;
    final localization = AppLocalizations.of(context);

    if (session == null || !session.isAdmin) {
      return AppShell(
        title: localization.text('admin'),
        child: const Center(child: Text('Admin login required.')),
      );
    }

    final dashboard = ref.watch(adminDashboardProvider);
    final products = ref.watch(catalogProvider);
    final categories = ref.watch(categoriesProvider);
    final orders = ref.watch(ordersOverviewProvider);

    return AppShell(
      title: localization.text('admin'),
      child: dashboard.when(
        data: (data) => Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Wrap(
              spacing: 16,
              runSpacing: 16,
              children: [
                StatCard(
                  label: 'Total ventas',
                  value: '\$${data.totalSales.toStringAsFixed(0)}',
                ),
                StatCard(
                  label: 'Total productos',
                  value: '${data.totalProducts}',
                ),
                StatCard(label: 'Total pedidos', value: '${data.totalOrders}'),
                StatCard(
                  label: 'Total clientes',
                  value: '${data.totalCustomers}',
                ),
                StatCard(
                  label: 'Ingresos mensuales',
                  value: '\$${data.monthlyRevenue.toStringAsFixed(0)}',
                ),
              ],
            ),
            const SizedBox(height: 32),
            SectionHeading(title: localization.text('analytics')),
            const SizedBox(height: 16),
            Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Expanded(
                  child: Card(
                    child: Padding(
                      padding: const EdgeInsets.all(20),
                      child: SizedBox(
                        height: 280,
                        child: BarChart(
                          BarChartData(
                            gridData: const FlGridData(show: false),
                            titlesData: FlTitlesData(
                              topTitles: const AxisTitles(
                                sideTitles: SideTitles(showTitles: false),
                              ),
                              rightTitles: const AxisTitles(
                                sideTitles: SideTitles(showTitles: false),
                              ),
                              bottomTitles: AxisTitles(
                                sideTitles: SideTitles(
                                  showTitles: true,
                                  getTitlesWidget: (value, meta) => Padding(
                                    padding: const EdgeInsets.only(top: 8),
                                    child: Text(
                                      data
                                          .monthlyRevenueTrend[value.toInt()]
                                          .label,
                                      style: Theme.of(
                                        context,
                                      ).textTheme.bodySmall,
                                    ),
                                  ),
                                  reservedSize: 40,
                                ),
                              ),
                            ),
                            barGroups: [
                              for (
                                var i = 0;
                                i < data.monthlyRevenueTrend.length;
                                i++
                              )
                                BarChartGroupData(
                                  x: i,
                                  barRods: [
                                    BarChartRodData(
                                      toY: data.monthlyRevenueTrend[i].value,
                                      width: 24,
                                    ),
                                  ],
                                ),
                            ],
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
                const SizedBox(width: 16),
                Expanded(
                  child: Card(
                    child: Padding(
                      padding: const EdgeInsets.all(20),
                      child: SizedBox(
                        height: 280,
                        child: PieChart(
                          PieChartData(
                            sections: [
                              for (final product in data.topProducts)
                                PieChartSectionData(
                                  title: product.name,
                                  value: product.revenue,
                                  radius: 90,
                                ),
                            ],
                          ),
                        ),
                      ),
                    ),
                  ),
                ),
              ],
            ),
            const SizedBox(height: 32),
            SectionHeading(
              title: 'Gestión de productos',
              action: FilledButton.icon(
                onPressed: () => _showProductDialog(
                  context,
                  ref,
                  categories.value ?? const [],
                  null,
                ),
                icon: const Icon(Icons.add),
                label: const Text('Nuevo producto'),
              ),
            ),
            const SizedBox(height: 16),
            products.when(
              data: (items) => Column(
                children: [
                  for (final product in items)
                    Card(
                      margin: const EdgeInsets.only(bottom: 12),
                      child: ListTile(
                        title: Text(product.name),
                        subtitle: Text(
                          '${product.categoryName} • Stock ${product.stock} • \$${product.price.toStringAsFixed(2)}',
                        ),
                        trailing: Wrap(
                          spacing: 8,
                          children: [
                            IconButton(
                              onPressed: () => _showProductDialog(
                                context,
                                ref,
                                categories.value ?? const [],
                                product,
                              ),
                              icon: const Icon(Icons.edit_outlined),
                            ),
                            IconButton(
                              onPressed: () async {
                                await ref
                                    .read(catalogRepositoryProvider)
                                    .deleteProduct(product.id);
                                ref.invalidate(catalogProvider);
                                ref.invalidate(featuredProductsProvider);
                                ref.invalidate(adminDashboardProvider);
                              },
                              icon: const Icon(Icons.delete_outline),
                            ),
                          ],
                        ),
                      ),
                    ),
                ],
              ),
              loading: () => const CircularProgressIndicator(),
              error: (error, stack) => Text(error.toString()),
            ),
            const SizedBox(height: 32),
            SectionHeading(title: 'Gestión de pedidos'),
            const SizedBox(height: 16),
            orders.when(
              data: (items) => Column(
                children: [
                  for (final order in items)
                    Card(
                      margin: const EdgeInsets.only(bottom: 12),
                      child: ListTile(
                        title: Text(order.customerName),
                        subtitle: Text(
                          'Total \$${order.total.toStringAsFixed(2)} • Estado ${order.status}',
                        ),
                        trailing: DropdownButton<String>(
                          value: order.status,
                          items:
                              const [
                                    'Pending',
                                    'Paid',
                                    'Shipped',
                                    'Completed',
                                    'Cancelled',
                                  ]
                                  .map(
                                    (status) => DropdownMenuItem(
                                      value: status,
                                      child: Text(status),
                                    ),
                                  )
                                  .toList(),
                          onChanged: (value) async {
                            if (value == null) return;
                            await ref
                                .read(adminRepositoryProvider)
                                .updateOrderStatus(order.id, value);
                            ref.invalidate(ordersOverviewProvider);
                            ref.invalidate(adminDashboardProvider);
                          },
                        ),
                      ),
                    ),
                ],
              ),
              loading: () => const CircularProgressIndicator(),
              error: (error, stack) => Text(error.toString()),
            ),
          ],
        ),
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stack) => Text(error.toString()),
      ),
    );
  }
}

Future<void> _showProductDialog(
  BuildContext context,
  WidgetRef ref,
  List<CategoryModel> categories,
  ProductModel? product,
) async {
  final nameController = TextEditingController(text: product?.name ?? '');
  final shortDescriptionController = TextEditingController(
    text: product?.shortDescription ?? '',
  );
  final descriptionController = TextEditingController(
    text: product?.description ?? '',
  );
  final priceController = TextEditingController(
    text: product?.price.toString() ?? '0',
  );
  final stockController = TextEditingController(
    text: product?.stock.toString() ?? '0',
  );
  final imageUrlController = TextEditingController(
    text: product?.imageUrl ?? '',
  );
  var selectedCategoryId =
      product?.categoryId ?? (categories.isNotEmpty ? categories.first.id : '');
  var isFeatured = product?.isFeatured ?? false;

  await showDialog<void>(
    context: context,
    builder: (dialogContext) => AlertDialog(
      title: Text(product == null ? 'Crear producto' : 'Editar producto'),
      content: StatefulBuilder(
        builder: (context, setState) => SizedBox(
          width: 520,
          child: SingleChildScrollView(
            child: Column(
              mainAxisSize: MainAxisSize.min,
              children: [
                DropdownButtonFormField<String>(
                  initialValue: selectedCategoryId.isEmpty
                      ? null
                      : selectedCategoryId,
                  items: categories
                      .map(
                        (category) => DropdownMenuItem(
                          value: category.id,
                          child: Text(category.name),
                        ),
                      )
                      .toList(),
                  onChanged: (value) =>
                      setState(() => selectedCategoryId = value ?? ''),
                  decoration: const InputDecoration(labelText: 'Categoría'),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: nameController,
                  decoration: const InputDecoration(labelText: 'Nombre'),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: shortDescriptionController,
                  decoration: const InputDecoration(
                    labelText: 'Descripción breve',
                  ),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: descriptionController,
                  decoration: const InputDecoration(labelText: 'Descripción'),
                  maxLines: 4,
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: priceController,
                  decoration: const InputDecoration(labelText: 'Precio'),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: stockController,
                  decoration: const InputDecoration(labelText: 'Stock'),
                ),
                const SizedBox(height: 12),
                TextField(
                  controller: imageUrlController,
                  decoration: const InputDecoration(labelText: 'Image URL'),
                ),
                const SizedBox(height: 12),
                SwitchListTile(
                  value: isFeatured,
                  onChanged: (value) => setState(() => isFeatured = value),
                  title: const Text('Destacado'),
                ),
              ],
            ),
          ),
        ),
      ),
      actions: [
        TextButton(
          onPressed: () => Navigator.of(dialogContext).pop(),
          child: const Text('Cancelar'),
        ),
        FilledButton(
          onPressed: () async {
            final payload = {
              'categoryId': selectedCategoryId,
              'name': nameController.text,
              'shortDescription': shortDescriptionController.text,
              'description': descriptionController.text,
              'price': double.tryParse(priceController.text) ?? 0,
              'stock': int.tryParse(stockController.text) ?? 0,
              'imageUrl': imageUrlController.text,
              'isFeatured': isFeatured,
            };

            if (product == null) {
              await ref.read(catalogRepositoryProvider).createProduct(payload);
            } else {
              await ref
                  .read(catalogRepositoryProvider)
                  .updateProduct(product.id, payload);
            }

            ref.invalidate(catalogProvider);
            ref.invalidate(featuredProductsProvider);
            ref.invalidate(adminDashboardProvider);
            if (context.mounted) {
              Navigator.of(dialogContext).pop();
            }
          },
          child: const Text('Guardar'),
        ),
      ],
    ),
  );
}
