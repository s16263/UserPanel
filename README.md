# UserPanel

Prosta aplikacja ASP.NET Core MVC pokazująca rejestrację, logowanie, prywatny panel użytkownika, prywatne notatki oraz stronę admina dostępną tylko dla roli Admin.

## Jak uruchomić aplikację

```bash
cd UserPanel
 dotnet restore
 dotnet run
```

Aplikacja używa SQLite. Plik bazy `userpanel.db` tworzy się automatycznie przy starcie aplikacji.

## Jak utworzyć użytkownika testowego

Zwykłego użytkownika można utworzyć przez stronę:

```text
/Account/Register
```

Każdy nowy użytkownik dostaje rolę `User`.

## Jak zalogować się jako Admin

Aplikacja przy starcie tworzy lokalnego użytkownika testowego:

```text
Email: admin@example.com
Password: Admin123!
```

To jest konto lokalne wyłącznie do testów.

## Gdzie jest kod hashowania hasła

Hashowanie hasła znajduje się w:

```text
Services/UserService.cs
```

Użyty został mechanizm:

```csharp
PasswordHasher<AppUser>
```

Hasło nie jest zapisywane w bazie w postaci jawnej.

## Gdzie jest konfiguracja uwierzytelniania

Konfiguracja cookie authentication znajduje się w:

```text
Program.cs
```

Wykorzystane są:

```csharp
AddAuthentication(...)
AddCookie(...)
UseAuthentication()
UseAuthorization()
```

## Które akcje są zabezpieczone przez Authorize

Panel użytkownika:

```text
Controllers/DashboardController.cs
```

jest zabezpieczony przez:

```csharp
[Authorize]
```

Panel administratora:

```text
Controllers/AdminController.cs
```

jest zabezpieczony przez:

```csharp
[Authorize(Roles = "Admin")]
```

## Odpowiedzi na pytania

### Dlaczego nie wolno przechowywać haseł w postaci jawnej?

Ponieważ w razie wycieku bazy danych atakujący od razu uzyskałby prawdziwe hasła użytkowników.

### Dlaczego sam SHA-256 nie jest dobrym wyborem do haseł?

SHA-256 jest szybki, więc atakujący może bardzo szybko sprawdzać wiele kombinacji haseł. Do haseł powinno się używać mechanizmów specjalnie do tego przeznaczonych, np. PasswordHasher, bcrypt, scrypt albo Argon2.

### Po co używa się soli?

Sól powoduje, że dwa takie same hasła mogą mieć różne hashe. Utrudnia to ataki słownikowe i użycie gotowych tablic hashy.

### Czym różni się sól od pieprzu?

Sól jest zwykle zapisywana razem z hashem i może być inna dla każdego hasła. Pieprz to dodatkowy sekret wspólny dla aplikacji, który powinien być przechowywany poza bazą danych.

### Czym różni się uwierzytelnienie od autoryzacji?

Uwierzytelnienie sprawdza, kim jest użytkownik. Autoryzacja sprawdza, czy ten użytkownik ma prawo wykonać daną akcję.

### Dlaczego ukrycie linku w widoku nie wystarcza jako zabezpieczenie?

Bo użytkownik może ręcznie wpisać adres URL. Zabezpieczenie musi być po stronie kontrolera lub akcji, np. przez `[Authorize]`.

### Dlaczego komunikat „nie ma takiego użytkownika” przy logowaniu może być problemem?

Taki komunikat zdradza, które adresy e-mail istnieją w systemie. Bezpieczniej pokazać ogólny komunikat, np. „Invalid login attempt”.
