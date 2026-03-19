import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';

class AppTheme {
  static ThemeData lightTheme() {
    const seed = Color(0xFFB4573D);
    const surface = Color(0xFFFCF7F1);

    final textTheme = TextTheme(
      displayLarge: GoogleFonts.playfairDisplay(fontWeight: FontWeight.w700),
      displayMedium: GoogleFonts.playfairDisplay(fontWeight: FontWeight.w700),
      headlineLarge: GoogleFonts.playfairDisplay(fontWeight: FontWeight.w700),
      headlineMedium: GoogleFonts.playfairDisplay(fontWeight: FontWeight.w600),
      titleLarge: GoogleFonts.manrope(fontWeight: FontWeight.w700),
      titleMedium: GoogleFonts.manrope(fontWeight: FontWeight.w600),
      bodyLarge: GoogleFonts.manrope(height: 1.5),
      bodyMedium: GoogleFonts.manrope(height: 1.45),
      labelLarge: GoogleFonts.manrope(fontWeight: FontWeight.w600),
    );

    final scheme = ColorScheme.fromSeed(
      seedColor: seed,
      brightness: Brightness.light,
      surface: surface,
    );

    return ThemeData(
      useMaterial3: true,
      colorScheme: scheme,
      textTheme: textTheme,
      scaffoldBackgroundColor: surface,
      cardTheme: const CardThemeData(
        elevation: 0,
        margin: EdgeInsets.zero,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.all(Radius.circular(28)),
        ),
      ),
      appBarTheme: AppBarTheme(
        backgroundColor: Colors.transparent,
        elevation: 0,
        scrolledUnderElevation: 0,
        centerTitle: false,
        titleTextStyle: textTheme.titleLarge,
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: Colors.white,
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(20),
          borderSide: BorderSide.none,
        ),
      ),
    );
  }

  static ThemeData darkTheme() {
    const seed = Color(0xFFD5896F);
    const surface = Color(0xFF111111);

    final base = lightTheme();
    return base.copyWith(
      colorScheme: ColorScheme.fromSeed(
        seedColor: seed,
        brightness: Brightness.dark,
        surface: surface,
      ),
      scaffoldBackgroundColor: surface,
      cardTheme: const CardThemeData(
        color: Color(0xFF1B1B1B),
        elevation: 0,
        margin: EdgeInsets.zero,
        shape: RoundedRectangleBorder(
          borderRadius: BorderRadius.all(Radius.circular(28)),
        ),
      ),
      inputDecorationTheme: InputDecorationTheme(
        filled: true,
        fillColor: const Color(0xFF1E1E1E),
        border: OutlineInputBorder(
          borderRadius: BorderRadius.circular(20),
          borderSide: BorderSide.none,
        ),
      ),
    );
  }
}
