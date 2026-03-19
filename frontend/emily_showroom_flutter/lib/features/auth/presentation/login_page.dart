import 'package:flutter/material.dart';
import 'package:flutter_riverpod/flutter_riverpod.dart';
import 'package:go_router/go_router.dart';

import '../../../app/app_localizations.dart';
import '../data/auth_repository.dart';

class LoginPage extends ConsumerStatefulWidget {
  const LoginPage({super.key});

  @override
  ConsumerState<LoginPage> createState() => _LoginPageState();
}

class _LoginPageState extends ConsumerState<LoginPage> {
  final _emailController = TextEditingController();
  final _passwordController = TextEditingController();
  final _fullNameController = TextEditingController();
  bool _registerMode = false;

  @override
  void dispose() {
    _emailController.dispose();
    _passwordController.dispose();
    _fullNameController.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final localization = AppLocalizations.of(context);
    final authState = ref.watch(authControllerProvider);
    final demoCredentials = ref.watch(demoCredentialsProvider);

    ref.listen(authControllerProvider, (previous, next) {
      next.whenOrNull(
        data: (value) {
          if (value != null) {
            context.go(value.isAdmin ? '/admin' : '/');
          }
        },
        error: (error, stackTrace) {
          ScaffoldMessenger.of(
            context,
          ).showSnackBar(SnackBar(content: Text(error.toString())));
        },
      );
    });

    return Scaffold(
      body: Center(
        child: ConstrainedBox(
          constraints: const BoxConstraints(maxWidth: 1000),
          child: Padding(
            padding: const EdgeInsets.all(24),
            child: Card(
              child: Padding(
                padding: const EdgeInsets.all(28),
                child: Row(
                  children: [
                    Expanded(
                      child: Column(
                        mainAxisSize: MainAxisSize.min,
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          Text(
                            localization.text(
                              _registerMode ? 'register' : 'login',
                            ),
                            style: Theme.of(context).textTheme.headlineMedium,
                          ),
                          const SizedBox(height: 12),
                          Text(localization.text('demoCredentials')),
                          const SizedBox(height: 24),
                          if (_registerMode) ...[
                            TextField(
                              controller: _fullNameController,
                              decoration: InputDecoration(
                                labelText: localization.text('fullName'),
                              ),
                            ),
                            const SizedBox(height: 16),
                          ],
                          TextField(
                            controller: _emailController,
                            decoration: InputDecoration(
                              labelText: localization.text('email'),
                            ),
                          ),
                          const SizedBox(height: 16),
                          TextField(
                            controller: _passwordController,
                            decoration: InputDecoration(
                              labelText: localization.text('password'),
                            ),
                            obscureText: true,
                          ),
                          const SizedBox(height: 20),
                          FilledButton(
                            onPressed: authState.isLoading
                                ? null
                                : () async {
                                    if (_registerMode) {
                                      await ref
                                          .read(authControllerProvider.notifier)
                                          .register(
                                            fullName: _fullNameController.text,
                                            email: _emailController.text,
                                            password: _passwordController.text,
                                          );
                                    } else {
                                      await ref
                                          .read(authControllerProvider.notifier)
                                          .login(
                                            email: _emailController.text,
                                            password: _passwordController.text,
                                          );
                                    }
                                  },
                            child: Text(
                              localization.text(
                                _registerMode ? 'register' : 'login',
                              ),
                            ),
                          ),
                          TextButton(
                            onPressed: () =>
                                setState(() => _registerMode = !_registerMode),
                            child: Text(
                              _registerMode
                                  ? localization.text('login')
                                  : localization.text('register'),
                            ),
                          ),
                        ],
                      ),
                    ),
                    const SizedBox(width: 24),
                    Expanded(
                      child: Column(
                        mainAxisSize: MainAxisSize.min,
                        crossAxisAlignment: CrossAxisAlignment.start,
                        children: [
                          if (demoCredentials.isNotEmpty)
                            for (final credential in demoCredentials)
                              Card(
                                child: ListTile(
                                  title: Text(credential['label']!),
                                  subtitle: Text(
                                    '${credential['email']}\n${credential['password']}',
                                  ),
                                  trailing: const Icon(
                                    Icons.arrow_forward_rounded,
                                  ),
                                  onTap: () {
                                    _emailController.text =
                                        credential['email']!;
                                    _passwordController.text =
                                        credential['password']!;
                                  },
                                ),
                              )
                          else
                            const Card(
                              child: ListTile(
                                title: Text('Demo credentials disabled'),
                                subtitle: Text(
                                  'Provide credentials from the active environment configuration.',
                                ),
                              ),
                            ),
                          const SizedBox(height: 24),
                          Text(
                            'JWT + Role Based Authorization + Riverpod session handling',
                            style: Theme.of(context).textTheme.bodyLarge,
                          ),
                        ],
                      ),
                    ),
                  ],
                ),
              ),
            ),
          ),
        ),
      ),
    );
  }
}
