import 'package:flutter/widgets.dart';

class AppLocalizations {
  AppLocalizations(this.locale);

  final Locale locale;

  static const supportedLocales = [Locale('es'), Locale('en')];

  static const Map<String, Map<String, String>> _localizedValues = {
    'es': {
      'brand': 'EmilyShowroom',
      'home': 'Inicio',
      'catalog': 'Catálogo',
      'cart': 'Carrito',
      'contact': 'Contacto',
      'admin': 'Admin',
      'crm': 'CRM',
      'login': 'Acceder',
      'logout': 'Salir',
      'heroTitle': 'Moda curada para retail premium y experiencias showroom.',
      'heroSubtitle': 'Una plataforma omnicanal para descubrir colecciones, gestionar pedidos y operar CRM con métricas en tiempo real.',
      'featuredProducts': 'Productos destacados',
      'categories': 'Categorías',
      'companyInfo': 'Información de la empresa',
      'companyCopy': 'EmilyShowroom combina presencia editorial, catálogo transaccional y operación comercial en una experiencia profesional y responsive.',
      'buyNow': 'Comprar',
      'addToCart': 'Añadir al carrito',
      'viewDetails': 'Ver detalle',
      'monthlyRevenue': 'Ingresos mensuales',
      'topProducts': 'Top productos',
      'salesGrowth': 'Crecimiento de ventas',
      'customers': 'Clientes',
      'orders': 'Pedidos',
      'products': 'Productos',
      'analytics': 'Analytics',
      'contactUs': 'Contáctanos',
      'send': 'Enviar',
      'language': 'Idioma',
      'lightDark': 'Tema automático',
      'adminAccess': 'Acceso administrativo',
      'customerAccess': 'Acceso cliente',
      'emptyCart': 'Tu carrito está vacío.',
      'checkout': 'Simular pago',
      'pipeline': 'Pipeline',
      'projectedSales': 'Ventas proyectadas',
      'activeOpportunities': 'Oportunidades activas',
      'email': 'Email',
      'password': 'Contraseña',
      'fullName': 'Nombre completo',
      'phone': 'Teléfono',
      'message': 'Mensaje',
      'register': 'Registrarse',
      'demoCredentials': 'Credenciales demo',
      'hello': 'Hola',
    },
    'en': {
      'brand': 'EmilyShowroom',
      'home': 'Home',
      'catalog': 'Catalog',
      'cart': 'Cart',
      'contact': 'Contact',
      'admin': 'Admin',
      'crm': 'CRM',
      'login': 'Sign in',
      'logout': 'Sign out',
      'heroTitle': 'Curated fashion for premium retail and showroom experiences.',
      'heroSubtitle': 'An omnichannel platform to discover collections, manage orders and operate CRM with live metrics.',
      'featuredProducts': 'Featured products',
      'categories': 'Categories',
      'companyInfo': 'Company information',
      'companyCopy': 'EmilyShowroom blends editorial presence, transactional catalog and commercial operations into one responsive professional experience.',
      'buyNow': 'Buy now',
      'addToCart': 'Add to cart',
      'viewDetails': 'View details',
      'monthlyRevenue': 'Monthly revenue',
      'topProducts': 'Top products',
      'salesGrowth': 'Sales growth',
      'customers': 'Customers',
      'orders': 'Orders',
      'products': 'Products',
      'analytics': 'Analytics',
      'contactUs': 'Contact us',
      'send': 'Send',
      'language': 'Language',
      'lightDark': 'Automatic theme',
      'adminAccess': 'Admin access',
      'customerAccess': 'Customer access',
      'emptyCart': 'Your cart is empty.',
      'checkout': 'Simulate checkout',
      'pipeline': 'Pipeline',
      'projectedSales': 'Projected sales',
      'activeOpportunities': 'Active opportunities',
      'email': 'Email',
      'password': 'Password',
      'fullName': 'Full name',
      'phone': 'Phone',
      'message': 'Message',
      'register': 'Register',
      'demoCredentials': 'Demo credentials',
      'hello': 'Hello',
    },
  };

  static AppLocalizations of(BuildContext context) {
    final localization = Localizations.of<AppLocalizations>(context, AppLocalizations);
    assert(localization != null, 'AppLocalizations not found in context');
    return localization!;
  }

  String text(String key) => _localizedValues[locale.languageCode]?[key] ?? key;

  static const delegate = _AppLocalizationsDelegate();
}

class _AppLocalizationsDelegate extends LocalizationsDelegate<AppLocalizations> {
  const _AppLocalizationsDelegate();

  @override
  bool isSupported(Locale locale) => AppLocalizations.supportedLocales.any((item) => item.languageCode == locale.languageCode);

  @override
  Future<AppLocalizations> load(Locale locale) async => AppLocalizations(locale);

  @override
  bool shouldReload(covariant LocalizationsDelegate<AppLocalizations> old) => false;
}
