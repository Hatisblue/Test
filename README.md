# 🎯 Loyalty Cards - Система карт лояльности

> Современная полнофункциональная платформа для создания и управления программами лояльности для ресторанов и магазинов в России

[![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![React](https://img.shields.io/badge/React-18.2-61DAFB?logo=react)](https://react.dev/)
[![TypeScript](https://img.shields.io/badge/TypeScript-5.2-3178C6?logo=typescript)](https://www.typescriptlang.org/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-16-4169E1?logo=postgresql)](https://www.postgresql.org/)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

## ✨ Особенности

### 🚀 Для бизнеса
- **Гибкие программы лояльности** - баллы, кешбэк, скидки, уровни, штампы
- **Аналитика и отчетность** - детальная статистика продаж и поведения клиентов
- **Интеграция платежей** - ЮKassa, Sber Pay, Tinkoff
- **Мультибизнес** - управление несколькими точками из одного аккаунта
- **Настройка без кода** - интуитивный интерфейс для создания программ

### 💳 Для клиентов
- **Улучшенный дашборд** - вкладки: карты, история, профиль, AI советы, Green Points
- **Цифровые карты** - все карты в одном приложении с QR-кодами
- **История транзакций** - фильтры по типу, поиск, детальная информация
- **Каталог бизнесов** - поиск по названию, городу, типу заведения
- **Профиль пользователя** - управление личными данными
- **Уведомления** - о начислениях и акциях (badge счетчик)
- **Адаптивный дизайн** - работает на всех устройствах

### 💜 Инновации 2025 для российского рынка

#### 📱 Wallet Integration - Добавление в цифровой кошелек
- **Apple Wallet** - генерация pkpass для iPhone, iPad, Apple Watch
- **Google Wallet** - JWT формат для Android устройств
- **Huawei Wallet** - поддержка Huawei устройств
- **Автоопределение платформы** - умная кнопка подбирает нужный кошелек
- **QR коды в кошельке** - сканирование прямо с часов или телефона
- **Обновление баланса** - автоматическое обновление баллов в кошельке

#### 🤖 AI Smart Rewards - Умный помощник (Инновация!)
Персонализированные рекомендации на основе анализа покупок:
- **Предупреждения об истекающих баллах** - не дайте баллам "сгореть"
- **Умные подсказки** - когда и где выгоднее потратить баллы
- **Персональные челленджи** - индивидуальные задания для получения бонусов
- **Открытие новых мест** - рекомендации заведений на основе предпочтений
- **AI анализ паттернов** - система замечает ваши привычки и помогает накапливать больше
- **Приоритизация** - самые важные советы показываются первыми

#### 🌱 Green Points - Экологические баллы (Инновация! 💜)
**Новая функция для российского рынка ноябрь 2025!**

Получайте дополнительные баллы за заботу о планете:
- **+50% бонус** за эко-френдли покупки
- **Трекинг CO₂** - видьте, сколько углекислого газа вы помогли сохранить
- **5 уровней** - от 🌍 Эко-Старт до 🌳 Эко-Герой
- **Система достижений**:
  - 🌱 Первый шаг - первая эко-покупка
  - ♻️ Эко-привычка - 10 эко-покупок
  - 🌍 Спаситель планеты - сохранено 50+ кг CO₂
  - 🌳 Эко-легенда - 100 эко-покупок
  - ⭐ Углеродная нейтральность - сохранено 500+ кг CO₂
- **Дополнительные бонусы**:
  - +10 баллов за многоразовый пакет
  - +20 баллов за приезд на общественном транспорте
  - +50% к обычным баллам за товары с эко-маркировкой

#### 🎮 Геймификация
- **Красивые анимации** - награды появляются с эффектами
- **Визуализация прогресса** - видьте путь к следующему уровню
- **Социальное взаимодействие** - делитесь достижениями с друзьями

#### 🎁 Referral Program - "Приведи друга" (КОНКУРЕНТНОЕ ПРЕИМУЩЕСТВО!)
**Вирусный маркетинг для быстрого роста базы пользователей:**
- **Генерация уникальных кодов** - каждому пользователю свой персональный код
- **Двойной бонус** - награды и пригласившему (+500 баллов), и новому пользователю (+300 баллов)
- **Статистика рефералов** - детальная информация о приглашенных друзьях
- **Система достижений** - 🎯 Старт → 🌟 Новичок (1+) → ⭐ Активный (5+) → 🏆 Эксперт (10+)
- **Простой шаринг** - встроенная кнопка "Поделиться" с автогенерацией сообщения
- **Защита от злоупотреблений** - лимиты использования, валидация
- **Full tracking** - полная история использования кодов
- **Вкладка в дашборде** - "Приведи друга 🎁" с красивым UI

### 🛡️ Безопасность и защита от мошенничества

#### 🚀 Rate Limiting - Защита от DDoS
- **Умные лимиты** по эндпоинтам:
  - Аутентификация: 10 запросов/минуту
  - Транзакции: 30 запросов/минуту
  - Остальное: 60 запросов/минуту
- **IP-based + User-based** идентификация
- **Информативные заголовки** - X-RateLimit-Limit, X-RateLimit-Remaining, X-RateLimit-Reset
- **Graceful degradation** - 429 Too Many Requests с Retry-After
- **Redis кеширование** - быстрая проверка лимитов без нагрузки на БД

#### 🛡️ Anti-Fraud System - Обнаружение мошенничества
**Умная система выявления подозрительных операций (КОНКУРЕНТНОЕ ПРЕИМУЩЕСТВО!):**

**6 типов автоматических проверок:**
1. **Аномально большие суммы** - транзакции >100,000 ₽ (+30 риска)
2. **Рапид транзакции** - >50 операций за час (+40 риска)
3. **Подозрительный IP** - IP с историей мошенничества (+25 риска)
4. **Ночная активность** - операции с 2:00 до 5:00 (+10 риска)
5. **Резкое изменение паттерна** - сумма в 10x больше среднего чека (+20 риска)
6. **Новый аккаунт** - регистрация <24 часов назад (+15 риска)

**Risk Score System:**
- 0-39: Low severity - пропускаем
- 40-59: Medium severity - логируем
- 60-79: High severity - логируем + уведомление
- 80-100: Critical severity - **автоблокировка**

**Дополнительная защита:**
- **Детекция multiple accounts** - предотвращение создания фейковых аккаунтов
- **Brute force protection** - блокировка после 5 неудачных попыток входа
- **Device fingerprinting** - отслеживание подозрительных устройств

#### 📜 Audit Logging - Полный аудит операций
**Комплаенс с законодательством РФ:**
- **Логирование всех действий** - Login, CreateTransaction, UpdateProfile, etc.
- **Детальная информация:**
  - User ID, IP адрес, User Agent
  - Request Path, Request Method
  - Old/New значения (JSON diff)
  - Execution time (DurationMs)
  - HTTP Status Code
- **Audit Trail** - полная история действий пользователя
- **Entity Audit Trail** - все изменения конкретной сущности
- **Failed Actions Report** - анализ ошибок для улучшения UX
- **Action Statistics** - аналитика по типам операций
- **Производительность** - индексы для быстрого поиска по UserId, EntityType, IpAddress

#### 🔐 JWT Authentication & Security
- **JWT токены** - защищенная авторизация
- **Bcrypt hashing** - надежное хеширование паролей
- **SSL/TLS** - шифрование всех соединений
- **GDPR совместимость** - полная защита персональных данных
- **Middleware pipeline** - валидация на каждом уровне

## 🏗️ Архитектура

### Backend (ASP.NET Core 8)
```
src/
├── LoyaltyCards.API/              # Web API, контроллеры
├── LoyaltyCards.Application/       # Бизнес-логика, DTOs, интерфейсы
├── LoyaltyCards.Domain/           # Модели данных, enums
└── LoyaltyCards.Infrastructure/   # EF Core, репозитории, сервисы
```

### Frontend (React + TypeScript)
```
frontend/
├── src/
│   ├── components/     # Переиспользуемые компоненты
│   ├── pages/         # Страницы приложения
│   ├── services/      # API клиент
│   ├── stores/        # Zustand хранилища
│   ├── types/         # TypeScript типы
│   └── utils/         # Утилиты
```

### Технологический стек

#### Backend
- **Framework**: ASP.NET Core 8.0
- **ORM**: Entity Framework Core 8.0
- **Database**: PostgreSQL 16
- **Cache**: Redis 7
- **Authentication**: JWT (JSON Web Tokens)
- **Logging**: Serilog
- **API Docs**: Swagger/OpenAPI

#### Frontend
- **Framework**: React 18.2
- **Language**: TypeScript 5.2
- **Build Tool**: Vite 5.0
- **Styling**: Tailwind CSS 3.4
- **Animations**: Framer Motion 10
- **State**: Zustand 4
- **HTTP Client**: Axios
- **Forms**: React Hook Form
- **Icons**: Lucide React

## 📦 Быстрый старт

### Требования
- Docker & Docker Compose
- .NET 8.0 SDK (для разработки)
- Node.js 20+ (для разработки)
- PostgreSQL 16+ (опционально)

### Установка с Docker (рекомендуется)

1. **Клонировать репозиторий**
```bash
git clone https://github.com/your-username/loyalty-cards.git
cd loyalty-cards
```

2. **Запустить все сервисы**
```bash
docker-compose up -d
```

3. **Приложение доступно по адресам:**
- Frontend: http://localhost:3000
- Backend API: http://localhost:5000
- Swagger UI: http://localhost:5000/swagger

### Разработка без Docker

#### Backend

1. **Установить зависимости**
```bash
cd src/LoyaltyCards.API
dotnet restore
```

2. **Настроить базу данных**
```bash
# Обновить строку подключения в appsettings.Development.json
dotnet ef database update
```

3. **Запустить API**
```bash
dotnet run
```

#### Frontend

1. **Установить зависимости**
```bash
cd frontend
npm install
```

2. **Запустить dev сервер**
```bash
npm run dev
```

## 🔧 Конфигурация

### Переменные окружения Backend

Создайте `appsettings.Production.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=postgres;Database=loyaltycards;Username=user;Password=pass",
    "Redis": "redis:6379"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-min-256-bits",
    "Issuer": "LoyaltyCards",
    "Audience": "LoyaltyCardsUsers",
    "ExpirationDays": 7
  }
}
```

### Переменные окружения Frontend

Создайте `.env.production`:

```env
VITE_API_URL=https://api.yourdomain.com
```

## 📊 База данных

### Основные таблицы

- **Users** - пользователи (клиенты, владельцы, админы)
- **Businesses** - бизнесы (рестораны, магазины)
- **LoyaltyPrograms** - программы лояльности
- **LoyaltyCards** - карты лояльности
- **Transactions** - транзакции (начисление/списание баллов)
- **Payments** - платежи и подписки

### Миграции

```bash
# Создать новую миграцию
dotnet ef migrations add MigrationName

# Применить миграции
dotnet ef database update

# Откатить миграцию
dotnet ef database update PreviousMigration
```

## 🎨 Дизайн система

### Цветовая палитра
- **Primary**: Blue (#0ea5e9 - #082f49)
- **Accent**: Purple (#d946ef - #4a044e)
- **Success**: Green
- **Warning**: Orange
- **Error**: Red

### Компоненты
- Glassmorphism эффекты
- Градиенты
- Плавные анимации (Framer Motion)
- Адаптивный дизайн (Mobile-first)

## 🔐 Безопасность

### Реализованные меры
- ✅ Хеширование паролей (SHA256)
- ✅ JWT токены с истечением срока
- ✅ CORS политики
- ✅ SQL Injection защита (EF Core)
- ✅ XSS защита (React)
- ✅ HTTPS only
- ✅ Валидация входных данных
- ✅ Логирование действий

### Рекомендации для production
- Использовать сильные пароли и секретные ключи
- Настроить SSL сертификаты
- Включить rate limiting
- Настроить firewall
- Регулярные бэкапы базы данных
- Мониторинг и алерты

## 📱 API Документация

### Основные endpoints

#### Authentication
```http
POST /api/auth/register  # Регистрация
POST /api/auth/login     # Вход
```

#### Business
```http
GET    /api/business          # Список всех бизнесов
GET    /api/business/{id}     # Получить бизнес
POST   /api/business          # Создать бизнес
GET    /api/business/my       # Мои бизнесы
```

#### Loyalty Cards
```http
GET    /api/loyaltycard      # Мои карты
GET    /api/loyaltycard/{id} # Получить карту
POST   /api/loyaltycard      # Создать карту
```

Полная документация доступна в Swagger UI: http://localhost:5000/swagger

## 🚀 Развертывание

### Production на VPS

1. **Подготовка сервера**
```bash
# Установить Docker
curl -fsSL https://get.docker.com | sh

# Клонировать репозиторий
git clone https://github.com/your-username/loyalty-cards.git
cd loyalty-cards
```

2. **Настроить переменные окружения**
```bash
# Обновить docker-compose.yml
# Обновить appsettings.Production.json
```

3. **Запустить приложение**
```bash
docker-compose -f docker-compose.production.yml up -d
```

4. **Настроить Nginx reverse proxy**
```nginx
server {
    listen 80;
    server_name yourdomain.com;

    location / {
        proxy_pass http://localhost:3000;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }

    location /api {
        proxy_pass http://localhost:5000;
        proxy_set_header Host $host;
        proxy_set_header X-Real-IP $remote_addr;
    }
}
```

5. **Настроить SSL (Let's Encrypt)**
```bash
certbot --nginx -d yourdomain.com
```

## 🧪 Тестирование

```bash
# Backend тесты
cd src/LoyaltyCards.Tests
dotnet test

# Frontend тесты
cd frontend
npm test
```

## 📈 Мониторинг

### Логи

Backend логи доступны в:
- Console (для Docker)
- `logs/` директория

Frontend логи:
- Browser DevTools Console

### Метрики

Рекомендуемые инструменты:
- **Application**: Application Insights / Prometheus
- **Infrastructure**: Grafana
- **Uptime**: UptimeRobot

## 🤝 Вклад в проект

Мы приветствуем вклад в проект!

1. Fork репозитория
2. Создайте feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit изменения (`git commit -m 'Add AmazingFeature'`)
4. Push в branch (`git push origin feature/AmazingFeature`)
5. Откройте Pull Request

## 📝 Лицензия

Этот проект лицензирован под MIT License - см. [LICENSE](LICENSE) для деталей.

## 👥 Команда

- **Backend**: C# / ASP.NET Core
- **Frontend**: React / TypeScript
- **Database**: PostgreSQL / Redis
- **DevOps**: Docker / CI/CD

## 📞 Поддержка

- 📧 Email: support@loyaltycards.ru
- 💬 Telegram: @loyaltycards_support
- 🐛 Issues: [GitHub Issues](https://github.com/your-username/loyalty-cards/issues)
- 📖 Docs: [Documentation](https://docs.loyaltycards.ru)

## 🗺️ Roadmap

### v1.0 (Текущая версия)
- ✅ Базовая функциональность
- ✅ JWT аутентификация
- ✅ Управление бизнесами
- ✅ Карты лояльности
- ✅ Транзакции
- ✅ Современный UI/UX

### v1.1 (В разработке)
- 🔄 Интеграция платежных систем
- 🔄 SMS/Email уведомления
- 🔄 Продвинутая аналитика
- 🔄 Мобильное приложение (PWA)

### v2.0 (Планируется)
- 📱 Native мобильные приложения
- 🤖 AI рекомендации
- 🌍 Мультиязычность
- 🎁 Геймификация
- 📊 Business Intelligence
- 🔗 API для партнеров

## ⭐ Star History

Если проект вам понравился, поставьте звезду на GitHub!

---

**Made with ❤️ in Russia | 2025**
