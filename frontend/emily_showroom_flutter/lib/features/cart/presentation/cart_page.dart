import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';

import '../../../app/app_localizations.dart';
import '../../auth/data/auth_repository.dart';
import '../data/cart_repository.dart';
import '../../shared/widgets/app_shell.dart';
import '../../shared/widgets/section_heading.dart';

class CartPage extends ConsumerWidget {
  const CartPage({super.key});

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final localization = AppLocalizations.of(context);
    final session = ref.watch(authControllerProvider).valueOrNull;
    final cartState = ref.watch(cartControllerProvider);

    if (session?.customerId == null) {
      return AppShell(
        title: localization.text('cart'),
        child: Center(child: Text('Login as customer to use the cart.')),
      );
    }

    return AppShell(
      title: localization.text('cart'),
      child: cartState.when(
        data: (cart) {
          if (cart == null || cart.items.isEmpty) {
            return Center(child: Text(localization.text('emptyCart')));
          }

          return Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              SectionHeading(title: localization.text('cart')),
              const SizedBox(height: 24),
              for (final item in cart.items)
                Card(
                  margin: const EdgeInsets.only(bottom: 16),
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Row(
                      children: [
                        ClipRRect(
                          borderRadius: BorderRadius.circular(16),
                          child: Image.network(
                            item.imageUrl,
                            width: 90,
                            height: 90,
                            fit: BoxFit.cover,
                          ),
                        ),
                        const SizedBox(width: 16),
                        Expanded(
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                item.productName,
                                style: Theme.of(context).textTheme.titleMedium,
                              ),
                              const SizedBox(height: 6),
                              Text('\$${item.unitPrice.toStringAsFixed(2)}'),
                            ],
                          ),
                        ),
                        IconButton(
                          onPressed: item.quantity > 1
                              ? () => ref
                                    .read(cartControllerProvider.notifier)
                                    .updateQuantity(item.id, item.quantity - 1)
                              : null,
                          icon: const Icon(Icons.remove_circle_outline),
                        ),
                        Text('${item.quantity}'),
                        IconButton(
                          onPressed: () => ref
                              .read(cartControllerProvider.notifier)
                              .updateQuantity(item.id, item.quantity + 1),
                          icon: const Icon(Icons.add_circle_outline),
                        ),
                        IconButton(
                          onPressed: () => ref
                              .read(cartControllerProvider.notifier)
                              .removeItem(item.id),
                          icon: const Icon(Icons.delete_outline),
                        ),
                      ],
                    ),
                  ),
                ),
              Card(
                child: Padding(
                  padding: const EdgeInsets.all(20),
                  child: Row(
                    children: [
                      Expanded(
                        child: Text(
                          'Total: \$${cart.total.toStringAsFixed(2)}',
                          style: Theme.of(context).textTheme.headlineSmall,
                        ),
                      ),
                      FilledButton(
                        onPressed: () async {
                          final order = await ref
                              .read(cartRepositoryProvider)
                              .checkout();
                          await ref
                              .read(cartControllerProvider.notifier)
                              .refreshCart();
                          if (context.mounted) {
                            ScaffoldMessenger.of(context).showSnackBar(
                              SnackBar(
                                content: Text(
                                  'Order ${order.id} created with status ${order.status}',
                                ),
                              ),
                            );
                          }
                        },
                        child: Text(localization.text('checkout')),
                      ),
                    ],
                  ),
                ),
              ),
            ],
          );
        },
        loading: () => const Center(child: CircularProgressIndicator()),
        error: (error, stack) => Text(error.toString()),
      ),
    );
  }
}
