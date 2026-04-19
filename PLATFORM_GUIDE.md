# 🏬 MallX Platform — دليل التشغيل الكامل

**الإصدار:** 1.0 Production  
**آخر تحديث:** أبريل 2026  
**المطور:** Excellence86

---

## 📋 فهرس المحتويات

1. [نظرة عامة على المنصة](#1-نظرة-عامة)
2. [البنية التقنية](#2-البنية-التقنية)
3. [النشر على Render.com](#3-النشر-على-rendercom)
4. [الإعداد الأولي بعد النشر](#4-الإعداد-الأولي)
5. [إدارة المول والمحلات](#5-إدارة-المول)
6. [تطبيق Flutter للعملاء](#6-تطبيق-flutter)
7. [لوحة تحكم الأدمن](#7-لوحة-الأدمن)
8. [API Reference](#8-api-reference)
9. [الصيانة الدورية](#9-الصيانة)
10. [حل المشاكل الشائعة](#10-حل-المشاكل)
11. [خارطة الدمج المستقبلي](#11-خارطة-الدمج)

---

## 1. نظرة عامة

### ما هو MallX؟

MallX هو **منصة SaaS متعددة المستأجرين** تمكّن أصحاب المولات من:
- إنشاء سوق رقمي لمتاجرهم
- إدارة الطلبات والتوصيل
- تفعيل نظام ولاء ومحفظة
- تتبع المبيعات والتحليلات

### الهيكل العام

```
                    ┌─────────────────────┐
                    │    العميل النهائي    │
                    └──────────┬──────────┘
                               │
         ┌─────────────────────┼─────────────────────┐
         │                     │                     │
    Flutter App         Next.js Frontend        Swagger API
   (iOS + Android)    (Admin Dashboard)        (للتطوير)
         │                     │
         └──────────┬──────────┘
                    │ HTTPS
         ┌──────────▼──────────┐
         │   ASP.NET Core 8    │  ← mallx-api.onrender.com
         │   (REST + SignalR)  │
         └──────────┬──────────┘
                    │
         ┌──────────┼──────────┐
         │          │          │
    PostgreSQL     Redis    Firebase
     (البيانات)   (الكاش)  (الإشعارات)
```

### الوحدات الجاهزة

| الوحدة | الوصف | الحالة |
|--------|-------|--------|
| Customer Auth | تسجيل دخول العملاء + JWT | ✅ جاهز |
| Cart & Orders | سلة متعددة المحلات | ✅ جاهز |
| Restaurant | قائمة طعام + طابور انتظار | ✅ جاهز |
| Booking | حجز مواعيد صالونات/عيادات | ✅ جاهز |
| Delivery | تتبع سائق real-time | ✅ جاهز |
| Loyalty | نقاط برونز/فضي/ذهبي | ✅ جاهز |
| Wallet | محفظة إلكترونية | ✅ جاهز |
| Promotions | كوبونات + فلاش سيل | ✅ جاهز |
| Referral | نظام إحالة الأصدقاء | ✅ جاهز |
| AI Chat | مساعد ذكي بـ Claude | ✅ جاهز |
| Analytics | تقارير وإحصاءات | ✅ جاهز |
| Feature Flags | تفعيل/تعطيل وحدات | ✅ جاهز |
| Monetization | خطط اشتراك + عمولات | ✅ جاهز |

---

## 2. البنية التقنية

### المكدسة التقنية (Tech Stack)

```
Backend:
  • ASP.NET Core 8         — الـ API الرئيسي
  • PostgreSQL 16          — قاعدة البيانات الرئيسية
  • Redis 7                — Cache + SignalR backplane
  • Entity Framework Core  — ORM (Code First)
  • SignalR                — Real-time (WebSocket)
  • BCrypt                 — تشفير كلمات المرور
  • JWT                    — المصادقة

Frontend:
  • Next.js 14             — لوحات التحكم (Admin + Store)
  • TypeScript             — لغة البرمجة
  • Recharts               — الرسوم البيانية
  • Tailwind CSS           — التصميم

Mobile:
  • Flutter 3.19           — تطبيق iOS + Android
  • Provider               — إدارة الحالة
  • Dio                    — HTTP Client
  • SignalR Dart           — Real-time

Infrastructure:
  • Render.com             — استضافة سحابية
  • Docker                 — حاويات
  • GitHub Actions         — CI/CD
  • Firebase FCM           — Push Notifications
  • Anthropic Claude       — الذكاء الاصطناعي
  • Paymob                 — البوابة الإلكترونية
```

### هيكل ملفات الكود

```
MallX/
├── backend/
│   ├── API/                    ← Controllers + Program.cs + Middleware
│   ├── Application/
│   │   ├── Services/           ← Business Logic (23+ service)
│   │   └── DTOs/               ← Request/Response models
│   ├── Domain/                 ← Entities + Domain Events
│   ├── Hubs/                   ← SignalR Hubs
│   └── Infrastructure/
│       ├── Data/               ← DbContext + Migrations
│       ├── BackgroundJobs/     ← 5 scheduled jobs
│       └── Caching/            ← Redis service
├── database/
│   ├── phase1_mallx_migration.sql
│   ├── phase2/ ... phase13/    ← ترتيبي
│   ├── seed/demo_seed_data.sql ← بيانات تجريبية
│   └── performance/indexes.sql ← فهارس الأداء
├── frontend/
│   ├── pages/mall-admin/       ← لوحة مول أدمن
│   ├── pages/store/            ← لوحة صاحب المحل
│   ├── pages/superadmin/       ← لوحة السوبر أدمن
│   └── pages/index.tsx         ← صفحة السوق العام
├── flutter/                    ← تطبيق العميل
├── tests/                      ← 77 اختبار آلي
├── render.yaml                 ← إعداد Render
├── docker/docker-compose.prod.yml
└── ci/github-actions.yml
```

---

## 3. النشر على Render.com

### الخطوة 1: GitHub Repository

```bash
# في مجلد المشروع المحلي
git init
git add .
git commit -m "🏬 MallX Production Ready"
git branch -M main
git remote add origin https://github.com/YOUR_USERNAME/mallx.git
git push -u origin main
```

### الخطوة 2: قاعدة البيانات

1. [dashboard.render.com](https://dashboard.render.com) ← **New** ← **PostgreSQL**
2. الإعدادات:
   - **Name:** `mallx-db`
   - **Database:** `mallxpro`
   - **User:** `mallx`
   - **Region:** Frankfurt
   - **Plan:** Free (للتجربة) / Starter ($7/شهر للإنتاج)
3. احفظ **Internal Database URL**

### الخطوة 3: Redis

1. **New** ← **Redis**
2. **Name:** `mallx-redis` / Region: Frankfurt / Plan: Free
3. احفظ **Internal Redis URL**

### الخطوة 4: تطبيق SQL Migrations

من Render Dashboard ← اختر mallx-db ← **Shell**:

```sql
-- تطبيق بالترتيب الصحيح
\i /path/to/phase1_mallx_migration.sql
\i /path/to/phase2/phase2_commission_payments.sql
\i /path/to/phase3/phase3_restaurant_booking_ratings.sql
\i /path/to/phase4/phase4_loyalty_promotions_push.sql
\i /path/to/phase6/phase6_map_search_drivers.sql
\i /path/to/phase9/phase9_wallet_referral_subscriptions.sql
\i /path/to/phase10/phase10_notifications_reviews_reorder.sql
\i /path/to/phase13/phase13_feature_flags_monetization.sql
\i /path/to/seed/demo_seed_data.sql
\i /path/to/performance/performance_indexes.sql
```

أو من terminal محلي:
```bash
DATABASE_URL="postgresql://mallx:PASSWORD@HOST/mallxpro"
for sql in phase1_mallx_migration.sql \
           phase2/phase2_commission_payments.sql \
           phase3/phase3_restaurant_booking_ratings.sql \
           phase4/phase4_loyalty_promotions_push.sql \
           phase6/phase6_map_search_drivers.sql \
           phase9/phase9_wallet_referral_subscriptions.sql \
           phase10/phase10_notifications_reviews_reorder.sql \
           phase13/phase13_feature_flags_monetization.sql \
           seed/demo_seed_data.sql \
           performance/performance_indexes.sql; do
  psql "$DATABASE_URL" -f "database/$sql"
  echo "✅ Applied: $sql"
done
```

### الخطوة 5: نشر الـ API

1. **New** ← **Web Service**
2. اختر GitHub repository
3. الإعدادات:
   ```
   Name:           mallx-api
   Runtime:        Docker
   Dockerfile:     ./backend/src/MesterX.API/Dockerfile
   Docker Context: ./backend
   Branch:         main
   Plan:           Starter ($7)
   ```
4. **Environment Variables** (الإلزامية):

| المتغير | القيمة |
|---------|--------|
| `ConnectionStrings__DefaultConnection` | Internal DB URL |
| `Redis__ConnectionString` | Internal Redis URL |
| `Jwt__Secret` | 64+ حرف عشوائي (انظر أدناه) |
| `Jwt__Issuer` | `mallxpro` |
| `Jwt__Audience` | `mallxpro-client` |
| `AllowedOrigins__0` | `https://mallx-frontend.onrender.com` |

5. **Environment Variables** (الاختيارية):

| المتغير | القيمة |
|---------|--------|
| `Anthropic__ApiKey` | sk-ant-... |
| `Paymob__ApiKey` | من dashboard.paymob.com |
| `Firebase__ServerKey` | من console.firebase.google.com |

**توليد JWT Secret:**
```bash
openssl rand -base64 64
```

### الخطوة 6: نشر الـ Frontend

1. **New** ← **Web Service**
2. اختر نفس المستودع
3. الإعدادات:
   ```
   Name:          mallx-frontend
   Runtime:       Node
   Root Dir:      frontend
   Build:         npm install && npm run build
   Start:         npm start
   Plan:          Free
   ```
4. Environment Variables:
   - `NEXT_PUBLIC_API_URL` = `https://mallx-api.onrender.com/api`
   - `NODE_ENV` = `production`

### الخطوة 7: التحقق

```bash
# API يعمل
curl https://mallx-api.onrender.com/health

# توقع:
# {"status":"Healthy","checks":[{"name":"npgsql","status":"Healthy"},{"name":"redis","status":"Healthy"}]}
```

---

## 4. الإعداد الأولي

### تسجيل أول مول

```bash
# إنشاء مول عبر SuperAdmin API
curl -X POST https://mallx-api.onrender.com/api/superadmin/malls \
  -H "Authorization: Bearer SUPER_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "مول النيل",
    "nameAr": "مول النيل",
    "slug": "nile-mall",
    "address": "القاهرة — وسط المدينة",
    "geoLat": 30.044420,
    "geoLng": 31.235712
  }'
```

### تفعيل Feature Flags للمول

```bash
# جلب كل الـ features
curl https://mallx-api.onrender.com/api/mall/admin/features \
  -H "Authorization: Bearer MALL_ADMIN_TOKEN"

# تفعيل AI Assistant
curl -X PATCH https://mallx-api.onrender.com/api/mall/admin/features/ai_assistant \
  -H "Authorization: Bearer MALL_ADMIN_TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"enabled": true}'
```

### بيانات تجريبية (Demo)

بعد تطبيق seed_data.sql، ستجد:

| البريد | كلمة المرور | المستوى |
|--------|-------------|---------|
| `maryam@demo.com` | `Demo123456` | Gold 🥇 |
| `ahmed@demo.com` | `Demo123456` | Silver 🥈 |
| `karim@demo.com` | `Demo123456` | Bronze 🥉 |

**كوبونات تجريبية:**
- `WELCOME20` — خصم 20%
- `SAVE50` — خصم 50 ج.م (بحد أدنى 200)
- `FREEDEL` — توصيل مجاني
- `GOLD30` — خصم 30% لعملاء Gold

---

## 5. إدارة المول

### لوحة تحكم مول أدمن

**الرابط:** `https://mallx-frontend.onrender.com/mall-admin`

**الوظائف المتاحة:**

```
الرئيسية       → KPIs + رسوم بيانية للإيرادات
التحليلات      → 5 فترات زمنية + أوقات ذروة
الطلبات        → جميع طلبات المول
التسويات       → عمولات المحلات الشهرية
العروض         → إنشاء كوبونات + فلاش سيل + إشعارات
تصدير البيانات → CSV لـ 5 أنواع تقارير
الميزات        → Feature Flags تفعيل/تعطيل
الاشتراك       → خطة الاشتراك الحالية + الترقية
```

### إضافة محل جديد

```bash
# عبر SuperAdmin
curl -X POST https://mallx-api.onrender.com/api/superadmin/stores \
  -H "Authorization: Bearer SUPER_TOKEN" \
  -d '{
    "mallId": "MALL_UUID",
    "name": "مطعم الشاورما",
    "storeType": "Restaurant",
    "floorNumber": 1,
    "planKey": "basic"
  }'
```

### إعداد خطط الاشتراك

الخطط الجاهزة في الكود:

| الخطة | السعر | المنتجات | العمولة |
|-------|-------|---------|---------|
| Free | 0 | 10 | 10% |
| Basic | 199 ج.م | 200 | 5% |
| Pro | 499 ج.م | 2000 | 3% |
| Enterprise | 999 ج.م | ∞ | 1.5% |

---

## 6. تطبيق Flutter

### بناء للإنتاج

```bash
cd flutter

# تثبيت الحزم
flutter pub get

# تشغيل محلي (للتطوير)
flutter run --dart-define=API_HOST=10.0.2.2 \
            --dart-define=API_SECURE=false \
            --dart-define=MALL_SLUG=mallx-demo

# بناء APK للإنتاج
flutter build apk --release \
  --dart-define=API_HOST=mallx-api.onrender.com \
  --dart-define=API_SECURE=true \
  --dart-define=MALL_SLUG=mallx-demo

# ملف APK يوجد في:
# build/app/outputs/flutter-apk/app-release.apk

# بناء iOS
flutter build ipa --release \
  --dart-define=API_HOST=mallx-api.onrender.com \
  --dart-define=API_SECURE=true
```

### إعداد Firebase للـ Push Notifications

1. اذهب إلى [console.firebase.google.com](https://console.firebase.google.com)
2. أنشئ مشروع جديد
3. أضف Android App:
   - Package name: `com.excellence86.mallx`
   - احفظ `google-services.json` في `flutter/android/app/`
4. أضف iOS App:
   - Bundle ID: `com.excellence86.mallx`
   - احفظ `GoogleService-Info.plist` في `flutter/ios/Runner/`
5. انسخ Server Key وأضفه في Render: `Firebase__ServerKey`

### شاشات التطبيق

```
التطبيق يحتوي على 34 شاشة:

المصادقة:       Login + Register (مع كود إحالة)
الرئيسية:       خريطة المول + Flash Sales + المحلات
المحل:          منتجات + بحث + تفاصيل منتج
الدفع:          Checkout + كوبون + محفظة + نقاط
الطلبات:        تاريخ الطلبات + تفاصيل
التتبع:         خريطة سائق real-time + مراحل الطلب
المطعم:         قائمة + طابور انتظار
الحجوزات:       مواعيد + تقييم
الولاء:         نقاط + مستويات + التقدم
العروض:         فلاش سيل + كوبونات
الخريطة:        تفاعلية مع مواقع المحلات
AI Chat:        محادثة مع المساعد الذكي
المحفظة:        شحن + سحب + تاريخ
الإحالة:        كود + مشاركة + مكافآت
الإشعارات:      مركز الإشعارات
تطبيق السائق:   GPS + استلام + توصيل
لوحة صاحب المحل: طلبات + طابور + إحصاءات
```

---

## 7. لوحة الأدمن

### لوحة صاحب المحل

**الرابط:** `https://mallx-frontend.onrender.com/store/dashboard`

```
📦 الطلبات الواردة    → قبول/رفض + تغيير الحالة
🍽️ طابور المطعم      → أرقام الانتظار + التقدم
📊 إحصاءات المحل     → إيرادات + أكثر المنتجات مبيعاً
```

### لوحة السوبر أدمن

**الرابط:** `https://mallx-frontend.onrender.com/superadmin`

```
إنشاء مول جديد
إيقاف/تفعيل محلات
عرض كل المولات + إيراداتها
إعدادات المنصة
```

---

## 8. API Reference

### Base URL
```
Production: https://mallx-api.onrender.com/api
Swagger:    https://mallx-api.onrender.com/swagger
```

### المصادقة
```bash
# تسجيل عميل جديد
POST /mall/auth/register
{
  "firstName": "أحمد",
  "lastName": "محمد",
  "email": "ahmed@example.com",
  "password": "SecurePass123!",
  "mallSlug": "mallx-demo"
}

# الرد:
{
  "success": true,
  "data": {
    "accessToken": "eyJ...",
    "refreshToken": "abc123...",
    "expiresIn": 3600,
    "customer": { ... }
  }
}
```

### استخدام التوكن
```bash
# كل الـ endpoints المحمية تحتاج:
Authorization: Bearer {accessToken}
```

### أهم الـ Endpoints

```
Authentication:
  POST   /mall/auth/register          تسجيل حساب جديد
  POST   /mall/auth/login             تسجيل دخول
  POST   /mall/auth/refresh           تجديد التوكن

Cart:
  GET    /mall/cart                   عرض السلة
  POST   /mall/cart/items             إضافة منتج
  PUT    /mall/cart/items             تعديل الكمية
  DELETE /mall/cart/items/{id}        حذف منتج
  DELETE /mall/cart                   إفراغ السلة

Orders:
  POST   /mall/orders/checkout        إتمام الطلب
  GET    /mall/orders                 تاريخ الطلبات
  GET    /mall/orders/{id}            تفاصيل طلب

Mall:
  GET    /mall/{mallId}               الصفحة الرئيسية
  GET    /mall/{mallId}/stores        المحلات
  GET    /mall/{mallId}/search        البحث

Loyalty:
  GET    /mall/loyalty/wallet         رصيد النقاط
  POST   /mall/loyalty/redeem         استخدام النقاط

Wallet:
  GET    /mall/wallet                 رصيد المحفظة
  POST   /mall/wallet/topup           شحن المحفظة

Admin:
  GET    /mall/admin/analytics        إحصاءات المول
  GET    /mall/admin/features         قائمة الميزات
  PATCH  /mall/admin/features/{key}   تفعيل/تعطيل
  GET    /mall/subscription/plans     خطط الاشتراك
  GET    /mall/admin/export/orders    تصدير الطلبات
```

### نموذج الاستجابة

```json
{
  "success": true,
  "data": { ... },
  "error": null,
  "timestamp": "2026-04-17T10:30:00Z"
}
```

```json
{
  "success": false,
  "data": null,
  "error": "رسالة الخطأ بالعربي",
  "timestamp": "2026-04-17T10:30:00Z"
}
```

---

## 9. الصيانة

### المهام اليومية (تلقائية)

| الوقت | المهمة |
|-------|--------|
| 02:00 | انتهاء صلاحية نقاط الولاء غير النشطة |
| 23:55 | حفظ snapshot يومي للتحليلات |
| كل دقيقة | إرسال الحملات المجدولة |
| كل 5 دقائق | إيقاف العروض المنتهية |
| كل 15 دقيقة | إلغاء تذاكر الطابور القديمة |

### مراقبة الصحة

```bash
# API Health Check
curl https://mallx-api.onrender.com/health

# Render Dashboard → Logs
# من: mallx-api → Logs Tab
```

### الـ Health Dashboard

افتح: `monitoring/health-dashboard.html` في browser
أدخل عنوان API → يتحدث تلقائياً كل 30 ثانية

### تحديث الكود (Deploy)

```bash
# أي push على main ← deploy تلقائي
git add .
git commit -m "fix: description"
git push origin main
# Render يبدأ build تلقائياً
```

### نسخ احتياطية للـ DB

```bash
# يدوياً
pg_dump $DATABASE_URL > backup_$(date +%Y%m%d).sql

# Render Free: لا backup تلقائي
# Render Starter+: backup يومي تلقائي
```

### مراقبة الأداء

```sql
-- أبطأ 10 queries
SELECT query, mean_exec_time, calls
FROM pg_stat_statements
ORDER BY mean_exec_time DESC
LIMIT 10;

-- حجم الجداول
SELECT tablename,
  pg_size_pretty(pg_total_relation_size(tablename::regclass))
FROM pg_tables
WHERE schemaname = 'public'
ORDER BY pg_total_relation_size(tablename::regclass) DESC;
```

---

## 10. حل المشاكل الشائعة

### API لا يستجيب

```bash
# تحقق من Status
curl https://mallx-api.onrender.com/health

# إذا 503: الخدمة نائمة (Free plan)
# انتظر 30-60 ثانية ثم أعد المحاولة
# الحل الدائم: ترقية لـ Starter plan
```

### خطأ في الـ DB Connection

```
Error: "Connection refused" or "SSL required"
```

**الحل:**
```
Render Dashboard → mallx-api → Environment
تأكد أن ConnectionStrings__DefaultConnection يحتوي Internal URL
(يبدأ بـ: postgresql://mallx:...@dpg-...internal:5432/mallxpro)
وليس External URL
```

### Flutter لا يتصل بالـ API

```dart
// تأكد من build command:
flutter build apk --dart-define=API_HOST=mallx-api.onrender.com \
                  --dart-define=API_SECURE=true

// للتطوير على Android emulator:
flutter run --dart-define=API_HOST=10.0.2.2 \
            --dart-define=API_SECURE=false
```

### SignalR لا يعمل

```
WebSocket connection failed
```

**الحل:**
```
Render يدعم WebSocket تلقائياً
تأكد أن الـ API يعمل على PORT الصحيح
تأكد من AllowedOrigins__0 في env vars
```

### JWT Token منتهي

```json
{ "error": "انتهت جلستك. سجل دخولك مجدداً." }
```

**الحل:** `POST /mall/auth/refresh` بالـ refresh token

### خطأ 402 عند إضافة منتج

```json
{
  "error": "وصلت للحد الأقصى",
  "requireUpgrade": true,
  "suggestedPlan": "pro"
}
```

**الحل:** ترقية الخطة في `/mall-admin/subscription`

---

## 11. خارطة الدمج المستقبلي

### المشاريع المحفوظة للدمج لاحقاً

```
1. MesterX Ultra v6       → نظام POS + مطعم متقدم + 2FA (TOTP)
2. MesterX Pro v7         → Offline Sync + AI Service + Reports
3. OmniX Platform (دمج)  → 5 أسابيع بناءً على merge_analysis.html
```

### خطة الدمج (OmniX Phase 14+)

**الهدف:** دمج الثلاثة في منصة واحدة

```
الأسبوع 1 (M1) — DB Consolidation:
  • Ultra v6 كـ master base
  • إضافة MallX Mall tables + B2C entities
  • إعادة تسمية Booking → StoreBooking/VendorBooking
  • توحيد NuGet على 8.0.8

الأسبوع 2 (M2) — Services Merge:
  • نقل كل MallX Services إلى OmniX.Application
  • Ultra AuthService (مع TOTP) كـ master
  • Pro SyncService + AIService بـ interface
  • إزالة MediatR (استبدال بـ direct injection)

الأسبوع 3 (M3) — Controllers + Hubs:
  • دمج جميع Controllers بـ route prefixes
  • دمج SignalR Hubs
  • Program.cs الموحّد
  • GitHub Actions للكل

الأسبوع 4 (M4) — Frontend + Mobile:
  • تحديث Flutter URLs
  • إضافة POS screen (من Ultra)
  • Next.js mono-repo (Admin + POS)

الأسبوع 5 (M5) — Production:
  • Schema موحّد
  • render.yaml للكل
  • اختبارات E2E
  • Documentation كاملة
```

### القرارات المحفوظة للدمج

```
① Ultra v6 هو الـ master — ليس MallX ولا Pro
② MallX تبقى B2C layer منفصلة داخل نفس repo
③ إزالة MediatR من MallX (تعقيد غير مبرر)
④ Pro يساهم بـ 3 فقط: SyncService + AIService + OfflineSync
⑤ Redis من MallX يُضاف لـ Ultra Infrastructure
⑥ CI/CD من MallX يُطبّق على الكل
```

---

## 📞 الدعم والمساهمة

```
البريد الإلكتروني: support@mallx.app
GitHub Issues:    github.com/excellence86/mallx/issues
Swagger Docs:     https://mallx-api.onrender.com/swagger
```

---

*MallX Platform — Excellence86 © 2026 — جميع الحقوق محفوظة*

**Build with ❤️ — 31,786 lines — 120 files — 14 phases — Production Ready**
