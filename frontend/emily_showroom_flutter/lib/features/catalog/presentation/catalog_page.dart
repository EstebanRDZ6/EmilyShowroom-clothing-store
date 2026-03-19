import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../app/app_localizations.dart';
import '../../cart/data/cart_repository.dart';
import '../../shared/widgets/app_shell.dart';
import '../../shared/widgets/product_card.dart';
import '../../shared/widgets/section_heading.dart';
import '../data/catalog_repository.dart';

class CatalogPage extends ConsumerWidget {
  const CatalogPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final localization = AppLocalizations.of(context);
    final catalog = ref.watch(catalogProvider);

    return AppShell(
      title: localization.text('catalog'),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          SectionHeading(
            title: localization.text('catalog'),
            subtitle: 'Modern apparel, accessories and curated collections.',
          ),
          const SizedBox(height: 24),
          catalog.when(
            data: (items) => GridView.builder(
              shrinkWrap: true,
              physics: const NeverScrollableScrollPhysics(),
              gridDelegate: const SliverGridDelegateWithMaxCrossAxisExtent(
                maxCrossAxisExtent: 340,
                childAspectRatio: 0.74,
                crossAxisSpacing: 16,
                mainAxisSpacing: 16,
              ),
              itemCount: items.length,
              itemBuilder: (context, index) {
                final product = items[index];
                return ProductCard(
                  product: product,
                  onTap: () => context.go('/product/${product.id}'),
                  onAddToCart: () => ref
                      .read(cartControllerProvider.notifier)
                      .addItem(product.id),
                );
              },
            ),
            loading: () => const Center(
              child: Padding(
                padding: EdgeInsets.all(24),
                child: CircularProgressIndicator(),
              ),
            ),
            error: (error, stack) => Text(error.toString()),
          ),
        ],
      ),
    );
  }
}
