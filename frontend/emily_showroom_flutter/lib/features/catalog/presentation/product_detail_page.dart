import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/app_localizations.dart';
import '../../cart/data/cart_repository.dart';
import '../../shared/widgets/app_shell.dart';
import '../data/catalog_repository.dart';

class ProductDetailPage extends ConsumerWidget {
  const ProductDetailPage({super.key, required this.productId});

  final String productId;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final localization = AppLocalizations.of(context);
    final productAsync = ref.watch(productDetailProvider(productId));

    return AppShell(
      title: localization.text('viewDetails'),
      child: productAsync.when(
        data: (product) => Card(
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Row(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                Expanded(
                  child: ClipRRect(
                    borderRadius: BorderRadius.circular(24),
                    child: Image.network(
                      product.imageUrl,
                      height: 520,
                      fit: BoxFit.cover,
                    ),
                  ),
                ),
                const SizedBox(width: 24),
                Expanded(
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        product.categoryName.toUpperCase(),
                        style: Theme.of(context).textTheme.labelLarge,
                      ),
                      const SizedBox(height: 12),
                      Text(
                        product.name,
                        style: Theme.of(context).textTheme.displaySmall,
                      ),
                      const SizedBox(height: 16),
                      Text(
                        product.description,
                        style: Theme.of(context).textTheme.bodyLarge,
                      ),
                      const SizedBox(height: 24),
                      Wrap(
                        spacing: 12,
                        runSpacing: 12,
                        children: [
                          Chip(label: Text('Stock: ${product.stock}')),
                          Chip(label: Text('Sales: ${product.salesCount}')),
                          Chip(label: Text(product.categoryName)),
                        ],
                      ),
                      const SizedBox(height: 24),
                      Text(
                        '\$${product.price.toStringAsFixed(2)}',
                        style: Theme.of(context).textTheme.headlineMedium,
                      ),
                      const SizedBox(height: 24),
                      Wrap(
                        spacing: 12,
                        children: [
                          FilledButton(
                            onPressed: () => ref
                                .read(cartControllerProvider.notifier)
                                .addItem(product.id),
                            child: Text(localization.text('addToCart')),
                          ),
                          OutlinedButton(
                            onPressed: () => ref
                                .read(cartControllerProvider.notifier)
                                .addItem(product.id),
                            child: Text(localization.text('buyNow')),
                          ),
                        ],
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ),
        ),
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stack) => Text(error.toString()),
      ),
    );
  }
}
