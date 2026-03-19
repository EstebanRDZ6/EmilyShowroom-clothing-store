import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../app/app.dart';
import '../../../app/app_localizations.dart';
import '../../auth/data/auth_repository.dart';

class AppShell extends ConsumerWidget {
  const AppShell({super.key, required this.child, this.title});

  final Widget child;
  final String? title;

  @override
  Widget build(BuildContext context, WidgetRef ref) {
    final localization = AppLocalizations.of(context);
    final session = ref.watch(authControllerProvider).valueOrNull;
    final theme = Theme.of(context);
    final compact = MediaQuery.of(context).size.width < 900;
    final matchedLocation = GoRouterState.of(context).matchedLocation;

    final destinations = [
      (localization.text('home'), '/'),
      (localization.text('catalog'), '/catalog'),
      (localization.text('cart'), '/cart'),
      (localization.text('contact'), '/contact'),
      (localization.text('admin'), '/admin'),
      (localization.text('crm'), '/crm'),
    ];

    return Scaffold(
      appBar: AppBar(
        title: Text(title ?? localization.text('brand')),
        actions: [
          PopupMenuButton<Locale>(
            tooltip: localization.text('language'),
            onSelected: (locale) =>
                ref.read(localeProvider.notifier).state = locale,
            itemBuilder: (context) => const [
              PopupMenuItem(value: Locale('es'), child: Text('ES')),
              PopupMenuItem(value: Locale('en'), child: Text('EN')),
            ],
            child: const Padding(
              padding: EdgeInsets.symmetric(horizontal: 12),
              child: Icon(Icons.language_outlined),
            ),
          ),
          TextButton(
            onPressed: () => context.go(session == null ? '/login' : '/'),
            child: Text(
              session == null
                  ? localization.text('login')
                  : '${localization.text('hello')}, ${session.fullName.split(' ').first}',
            ),
          ),
          if (session != null)
            IconButton(
              onPressed: () async {
                await ref.read(authControllerProvider.notifier).logout();
                if (context.mounted) {
                  context.go('/');
                }
              },
              icon: const Icon(Icons.logout_rounded),
            ),
          const SizedBox(width: 12),
        ],
      ),
      drawer: compact
          ? Drawer(
              child: ListView(
                padding: const EdgeInsets.symmetric(vertical: 24),
                children: [
                  Padding(
                    padding: const EdgeInsets.symmetric(horizontal: 24),
                    child: Text(
                      localization.text('brand'),
                      style: theme.textTheme.headlineSmall,
                    ),
                  ),
                  const SizedBox(height: 16),
                  for (final destination in destinations)
                    ListTile(
                      title: Text(destination.$1),
                      onTap: () => context.go(destination.$2),
                    ),
                ],
              ),
            )
          : null,
      body: Container(
        decoration: const BoxDecoration(
          gradient: LinearGradient(
            begin: Alignment.topLeft,
            end: Alignment.bottomRight,
            colors: [Color(0x26B4573D), Color(0x00000000), Color(0x1A2D4B73)],
          ),
        ),
        child: Row(
          children: [
            if (!compact)
              NavigationRail(
                selectedIndex: () {
                  final index = destinations.indexWhere(
                    (item) => item.$2 == matchedLocation,
                  );
                  return index < 0 ? 0 : index;
                }(),
                labelType: NavigationRailLabelType.all,
                onDestinationSelected: (index) =>
                    context.go(destinations[index].$2),
                destinations: [
                  for (final destination in destinations)
                    NavigationRailDestination(
                      icon: const Icon(Icons.circle_outlined, size: 12),
                      selectedIcon: const Icon(Icons.circle, size: 12),
                      label: Text(destination.$1),
                    ),
                ],
              ),
            Expanded(
              child: SafeArea(
                child: SingleChildScrollView(
                  padding: const EdgeInsets.all(24),
                  child: Center(
                    child: ConstrainedBox(
                      constraints: const BoxConstraints(maxWidth: 1400),
                      child: child,
                    ),
                  ),
                ),
              ),
            ),
          ],
        ),
      ),
    );
  }
}
