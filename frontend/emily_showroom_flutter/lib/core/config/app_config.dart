enum AppEnvironment { dev, staging, prod }

class AppConfig {
  static const String _environmentName = String.fromEnvironment(
    'APP_ENV',
    defaultValue: 'dev',
  );
  static const String _apiBaseUrlOverride = String.fromEnvironment(
    'API_BASE_URL',
    defaultValue: '',
  );
  static const String _showDemoCredentials = String.fromEnvironment(
    'SHOW_DEMO_CREDENTIALS',
    defaultValue: 'true',
  );
  static const String _demoAdminEmail = String.fromEnvironment(
    'DEMO_ADMIN_EMAIL',
    defaultValue: 'admin@emilyshowroom.com',
  );
  static const String _demoAdminPassword = String.fromEnvironment(
    'DEMO_ADMIN_PASSWORD',
    defaultValue: 'Admin123!',
  );
  static const String _demoCustomerEmail = String.fromEnvironment(
    'DEMO_CUSTOMER_EMAIL',
    defaultValue: 'lucia@client.com',
  );
  static const String _demoCustomerPassword = String.fromEnvironment(
    'DEMO_CUSTOMER_PASSWORD',
    defaultValue: 'Client123!',
  );

  static AppEnvironment get environment {
    switch (_environmentName.toLowerCase()) {
      case 'prod':
      case 'production':
        return AppEnvironment.prod;
      case 'staging':
        return AppEnvironment.staging;
      default:
        return AppEnvironment.dev;
    }
  }

  static String get apiBaseUrl {
    if (_apiBaseUrlOverride.isNotEmpty) {
      return _apiBaseUrlOverride;
    }

    switch (environment) {
      case AppEnvironment.prod:
        return 'https://api.emilyshowroom.com/api';
      case AppEnvironment.staging:
        return 'https://staging-api.emilyshowroom.com/api';
      case AppEnvironment.dev:
        return 'https://localhost:7140/api';
    }
  }

  static const String brandName = 'EmilyShowroom';

  static bool get showDemoCredentials =>
      _showDemoCredentials.toLowerCase() == 'true';

  static String get adminEmail => _demoAdminEmail;
  static String get adminPassword => _demoAdminPassword;
  static String get customerEmail => _demoCustomerEmail;
  static String get customerPassword => _demoCustomerPassword;
}
