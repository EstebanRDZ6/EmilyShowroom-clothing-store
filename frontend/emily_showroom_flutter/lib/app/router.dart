import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../features/auth/presentation/login_page.dart';
import '../features/cart/presentation/cart_page.dart';
import '../features/catalog/presentation/catalog_page.dart';
import '../features/catalog/presentation/home_page.dart';
import '../features/catalog/presentation/product_detail_page.dart';
import '../features/contact/presentation/contact_page.dart';
import '../features/crm/presentation/crm_dashboard_page.dart';
import '../features/dashboard/presentation/admin_dashboard_page.dart';

final appRouterProvider = Provider<GoRouter>((ref) {
  return GoRouter(
    initialLocation: '/',
    routes: [
      GoRoute(path: '/', builder: (context, state) => const HomePage()),
      GoRoute(
        path: '/catalog',
        builder: (context, state) => const CatalogPage(),
      ),
      GoRoute(
        path: '/product/:productId',
        builder: (context, state) =>
            ProductDetailPage(productId: state.pathParameters['productId']!),
      ),
      GoRoute(path: '/cart', builder: (context, state) => const CartPage()),
      GoRoute(
        path: '/contact',
        builder: (context, state) => const ContactPage(),
      ),
      GoRoute(path: '/login', builder: (context, state) => const LoginPage()),
      GoRoute(
        path: '/admin',
        builder: (context, state) => const AdminDashboardPage(),
      ),
      GoRoute(
        path: '/crm',
        builder: (context, state) => const CrmDashboardPage(),
      ),
    ],
  );
});
