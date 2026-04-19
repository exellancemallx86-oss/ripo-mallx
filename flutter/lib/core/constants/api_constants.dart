// ══════════════════════════════════════════════════════════════════════════
//  MallX — API Constants
//  Server URL is injected at build time via --dart-define
//  Build: flutter build apk --dart-define=API_HOST=mallx-api.onrender.com
//  Dev:   flutter run  (uses localhost)
// ══════════════════════════════════════════════════════════════════════════

const String _envHost = String.fromEnvironment(
  'API_HOST',
  defaultValue: 'localhost',
);
const bool _isSecure = String.fromEnvironment(
  'API_SECURE',
  defaultValue: 'false',
) == 'true';

// ─── Core Config ──────────────────────────────────────────────────────────
const String kServerHost = _envHost;
const String kScheme     = _isSecure ? 'https' : 'http';
const String kWsScheme   = _isSecure ? 'wss'   : 'ws';
const int    kPort       = _isSecure ? 443     : 10000;

// For local dev override (only if env not set):
// const String kServerHost = '10.0.2.2'; // Android emulator
// const String kServerHost = '192.168.1.x'; // physical device LAN

final String kBaseUrl    = '$kScheme://$kServerHost${_isSecure ? '' : ':$kPort'}/api';
final String kHubBaseUrl = '$kScheme://$kServerHost${_isSecure ? '' : ':$kPort'}';

const String kMallSlug = String.fromEnvironment('MALL_SLUG', defaultValue: 'mallx-demo');

// ── API Timeouts ───────────────────────────────────────────────────────────
const int kConnectTimeoutSec = 30;
const int kReceiveTimeoutSec = 30;
const int kStreamTimeoutSec  = 120;

// ══════════════════════════════════════════════════════════════════════════
//  API ENDPOINTS
// ══════════════════════════════════════════════════════════════════════════
class ApiEndpoints {
  ApiEndpoints._();

  static String get hubBaseUrl => kHubBaseUrl;

  // Auth
  static const register    = '/mall/auth/register';
  static const login       = '/mall/auth/login';
  static const refresh     = '/mall/auth/refresh';
  static const me          = '/mall/auth/me';

  // Cart & Orders
  static const cart        = '/mall/cart';
  static const cartItems   = '/mall/cart/items';
  static String cartItem(String id) => '/mall/cart/items/$id';
  static const checkout    = '/mall/orders/checkout';
  static const orders      = '/mall/orders';
  static String order(String id)      => '/mall/orders/$id';
  static String orderTrack(String id) => '/mall/orders/$id/track';

  // Mall
  static String mallHome(String mallId)   => '/mall/$mallId';
  static String mallStores(String mallId) => '/mall/$mallId/stores';
  static String mallStore(String mallId, String storeId) => '/mall/$mallId/stores/$storeId';
  static String mallSearch(String mallId) => '/mall/$mallId/search';
  static String mallMap(String mallId)    => '/mall/$mallId/map';

  // Restaurant / Booking
  static String storeMenu(String storeId) => '/mall/stores/$storeId/menu';
  static const restaurantQueue = '/mall/store/restaurant/queue';
  static const bookings        = '/mall/bookings';
  static const myBookings      = '/mall/bookings/my';
  static String cancelBooking(String id) => '/mall/bookings/$id';

  // Loyalty & Promotions
  static const loyaltyWallet = '/mall/loyalty/wallet';
  static const loyaltyRedeem = '/mall/loyalty/redeem';
  static const promotions    = '/mall/promotions';
  static const couponApply   = '/mall/promotions/coupon/apply';

  // Wallet & Referral
  static const wallet        = '/mall/wallet';
  static const walletTopUp   = '/mall/wallet/topup';
  static const walletSpend   = '/mall/wallet/spend';
  static const referralCode  = '/mall/referral/code';
  static const referralApply = '/mall/referral/apply';

  // Notifications
  static const notifications = '/mall/notifications';
  static const unreadCount   = '/mall/notifications/unread-count';
  static const markAllRead   = '/mall/notifications/mark-all-read';
  static String markRead(String id) => '/mall/notifications/$id/read';

  // AI
  static String aiChat(String mallId)   => '/mall/$mallId/ai/chat';
  static String aiStream(String mallId) => '/mall/$mallId/ai/chat/stream';

  // Store Owner
  static const storeOrders = '/mall/store/orders/incoming';
  static String updateStatus(String id) => '/mall/store/orders/$id/status';
  static const storeAnalytics = '/mall/store/analytics';

  // SignalR Hubs
  static const hubOrders  = '/hubs/orders';
  static const hubDrivers = '/hubs/drivers';
}

// ══════════════════════════════════════════════════════════════════════════
//  STORAGE KEYS
// ══════════════════════════════════════════════════════════════════════════
class StorageKeys {
  StorageKeys._();
  static const accessToken  = 'access_token';
  static const refreshToken = 'refresh_token';
  static const onboarded    = 'onboarded';
  static const mallId       = 'mall_id';
  static const themeMode    = 'theme_mode';
}

// ══════════════════════════════════════════════════════════════════════════
//  APP STRINGS (Arabic)
// ══════════════════════════════════════════════════════════════════════════
class AppStrings {
  AppStrings._();
  static const appName    = 'MallX';
  static const appTagline = 'كل اللي محتاجه في مول واحد';
  static const egpUnit    = 'ج.م';
  static const loading    = 'جاري التحميل...';
  static const retry      = 'إعادة المحاولة';
  static const cancel     = 'إلغاء';
  static const confirm    = 'تأكيد';
}

// ══════════════════════════════════════════════════════════════════════════
//  STATUS / LABEL MAPS
// ══════════════════════════════════════════════════════════════════════════
const Map<String, String> kOrderStatusAr = {
  'Placed':    'تم الاستلام',
  'Confirmed': 'مؤكد',
  'Preparing': 'قيد التحضير',
  'Ready':     'جاهز',
  'PickedUp':  'في الطريق',
  'Delivered': 'تم التسليم ✅',
  'Cancelled': 'ملغى',
};

const Map<String, String> kFulfillmentAr = {
  'Delivery': '🚗 توصيل',
  'Pickup':   '🏪 استلام',
  'InStore':  '🏬 داخل المول',
};

const Map<String, String> kPaymentAr = {
  'Cash':   '💵 كاش عند الاستلام',
  'Card':   '💳 بطاقة',
  'Fawry':  '🟡 فوري',
  'Wallet': '💰 المحفظة',
  'Points': '⭐ نقاط الولاء',
};

const Map<String, String> kTierAr = {
  'Bronze': 'برونزي 🥉',
  'Silver': 'فضي 🥈',
  'Gold':   'ذهبي 🥇',
};
