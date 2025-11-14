import { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { useNavigate, Link } from 'react-router-dom';
import {
  Sparkles,
  CreditCard,
  History,
  User as UserIcon,
  LogOut,
  Search,
  Bell,
  Settings,
  TrendingUp,
  Gift,
  Star,
  Leaf,
  Bot
} from 'lucide-react';
import { useAuthStore } from '../stores/authStore';
import { loyaltyCardService, type LoyaltyCard } from '../services/api';
import { toast } from 'sonner';
import QRCode from 'qrcode.react';
import TransactionHistory from '../components/features/TransactionHistory';
import { AIRecommendations } from '../components/features/AIRecommendations';
import { GreenPointsDashboard } from '../components/features/GreenPointsDashboard';
import { AddToWalletButton } from '../components/features/AddToWalletButton';
import { ReferralProgram } from '../components/features/ReferralProgram';

type Tab = 'cards' | 'history' | 'profile' | 'ai' | 'green' | 'referral';

const ImprovedDashboard = () => {
  const { user, logout, isAuthenticated } = useAuthStore();
  const [activeTab, setActiveTab] = useState<Tab>('cards');
  const [cards, setCards] = useState<LoyaltyCard[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedCard, setSelectedCard] = useState<LoyaltyCard | null>(null);
  const navigate = useNavigate();

  useEffect(() => {
    if (!isAuthenticated) {
      navigate('/login');
      return;
    }
    loadCards();
  }, [isAuthenticated, navigate]);

  const loadCards = async () => {
    try {
      const data = await loyaltyCardService.getMy();
      setCards(data);
    } catch (error) {
      toast.error('Ошибка загрузки карт');
    } finally {
      setLoading(false);
    }
  };

  const handleLogout = () => {
    logout();
    navigate('/');
    toast.success('Вы вышли из системы');
  };

  const totalPoints = cards.reduce((sum, card) => sum + card.currentPoints, 0);
  const totalEarned = cards.reduce((sum, card) => sum + card.totalEarnedPoints, 0);

  const tabs = [
    { id: 'cards', label: 'Мои карты', icon: <CreditCard className="w-5 h-5" /> },
    { id: 'ai', label: 'AI Советы 💜', icon: <Bot className="w-5 h-5" /> },
    { id: 'green', label: 'Green Points', icon: <Leaf className="w-5 h-5" /> },
    { id: 'referral', label: 'Приведи друга 🎁', icon: <Gift className="w-5 h-5" /> },
    { id: 'history', label: 'История', icon: <History className="w-5 h-5" /> },
    { id: 'profile', label: 'Профиль', icon: <UserIcon className="w-5 h-5" /> },
  ];

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100">
      {/* Header */}
      <div className="glass border-b border-white/20 sticky top-0 z-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center h-20">
            <div className="flex items-center space-x-2">
              <Sparkles className="w-8 h-8 text-primary-600" />
              <span className="text-2xl font-bold gradient-text">Loyalty Cards</span>
            </div>

            <div className="flex items-center space-x-4">
              <Link to="/catalog">
                <motion.button
                  whileHover={{ scale: 1.05 }}
                  whileTap={{ scale: 0.95 }}
                  className="btn-secondary flex items-center space-x-2"
                >
                  <Search className="w-5 h-5" />
                  <span className="hidden sm:inline">Каталог</span>
                </motion.button>
              </Link>

              <motion.button
                whileHover={{ scale: 1.05 }}
                whileTap={{ scale: 0.95 }}
                className="relative btn-secondary"
              >
                <Bell className="w-5 h-5" />
                <span className="absolute -top-1 -right-1 w-4 h-4 bg-red-500 rounded-full text-xs text-white flex items-center justify-center">
                  3
                </span>
              </motion.button>

              <div className="flex items-center space-x-2 px-4 py-2 rounded-xl glass">
                <div className="text-right">
                  <div className="text-sm text-slate-600">Баллов</div>
                  <div className="font-bold text-lg gradient-text">{totalPoints.toLocaleString()}</div>
                </div>
              </div>

              <motion.button
                whileHover={{ scale: 1.05 }}
                whileTap={{ scale: 0.95 }}
                onClick={handleLogout}
                className="btn-secondary"
              >
                <LogOut className="w-5 h-5" />
              </motion.button>
            </div>
          </div>

          {/* Tabs */}
          <div className="flex space-x-1 border-t border-white/20 pt-4 -mb-px">
            {tabs.map((tab) => (
              <motion.button
                key={tab.id}
                whileHover={{ scale: 1.02 }}
                whileTap={{ scale: 0.98 }}
                onClick={() => setActiveTab(tab.id as Tab)}
                className={`px-6 py-3 rounded-t-xl font-semibold transition-all flex items-center space-x-2 ${
                  activeTab === tab.id
                    ? 'bg-white text-primary-600 shadow-lg'
                    : 'text-slate-600 hover:text-slate-900 hover:bg-white/50'
                }`}
              >
                {tab.icon}
                <span>{tab.label}</span>
              </motion.button>
            ))}
          </div>
        </div>
      </div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-8">
        {/* Stats Cards */}
        {activeTab === 'cards' && (
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              className="card"
            >
              <div className="flex items-center space-x-4">
                <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-primary-500 to-accent-500 flex items-center justify-center">
                  <CreditCard className="w-6 h-6 text-white" />
                </div>
                <div>
                  <div className="text-2xl font-bold">{cards.length}</div>
                  <div className="text-slate-600">Активных карт</div>
                </div>
              </div>
            </motion.div>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.1 }}
              className="card"
            >
              <div className="flex items-center space-x-4">
                <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-green-500 to-emerald-500 flex items-center justify-center">
                  <TrendingUp className="w-6 h-6 text-white" />
                </div>
                <div>
                  <div className="text-2xl font-bold">{totalPoints.toLocaleString()}</div>
                  <div className="text-slate-600">Доступно баллов</div>
                </div>
              </div>
            </motion.div>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.2 }}
              className="card"
            >
              <div className="flex items-center space-x-4">
                <div className="w-12 h-12 rounded-xl bg-gradient-to-br from-orange-500 to-red-500 flex items-center justify-center">
                  <Gift className="w-6 h-6 text-white" />
                </div>
                <div>
                  <div className="text-2xl font-bold">{totalEarned.toLocaleString()}</div>
                  <div className="text-slate-600">Накоплено всего</div>
                </div>
              </div>
            </motion.div>
          </div>
        )}

        {/* Content */}
        {activeTab === 'cards' && (
          <div className="space-y-6">
            <div className="flex justify-between items-center">
              <h2 className="text-2xl font-bold">Мои карты</h2>
              <Link to="/catalog">
                <motion.button
                  whileHover={{ scale: 1.05 }}
                  whileTap={{ scale: 0.95 }}
                  className="btn-primary flex items-center space-x-2"
                >
                  <Star className="w-5 h-5" />
                  <span>Добавить карту</span>
                </motion.button>
              </Link>
            </div>

            {loading ? (
              <div className="text-center py-12">
                <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto"></div>
              </div>
            ) : cards.length === 0 ? (
              <div className="card text-center py-12">
                <CreditCard className="w-16 h-16 text-slate-300 mx-auto mb-4" />
                <h3 className="text-xl font-semibold mb-2">У вас пока нет карт</h3>
                <p className="text-slate-600 mb-6">Найдите любимые заведения в каталоге</p>
                <Link to="/catalog">
                  <motion.button
                    whileHover={{ scale: 1.05 }}
                    whileTap={{ scale: 0.95 }}
                    className="btn-primary"
                  >
                    Открыть каталог
                  </motion.button>
                </Link>
              </div>
            ) : (
              <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                {cards.map((card, index) => (
                  <motion.div
                    key={card.id}
                    initial={{ opacity: 0, scale: 0.9 }}
                    animate={{ opacity: 1, scale: 1 }}
                    transition={{ delay: index * 0.1 }}
                    whileHover={{ scale: 1.02, y: -5 }}
                    className="card cursor-pointer bg-gradient-to-br from-primary-500 to-accent-500 text-white relative overflow-hidden"
                    onClick={() => setSelectedCard(card)}
                  >
                    <div className="absolute top-0 right-0 w-32 h-32 bg-white/10 rounded-full -mr-16 -mt-16"></div>
                    <div className="absolute bottom-0 left-0 w-24 h-24 bg-white/10 rounded-full -ml-12 -mb-12"></div>

                    <div className="relative z-10">
                      <div className="flex justify-between items-start mb-6">
                        <div>
                          <div className="text-sm opacity-90 mb-1">Карта лояльности</div>
                          <div className="text-2xl font-bold">{card.business.name}</div>
                        </div>
                        <div className="w-12 h-12 bg-white/20 backdrop-blur-sm rounded-xl flex items-center justify-center">
                          <CreditCard className="w-6 h-6" />
                        </div>
                      </div>

                      <div className="mb-6">
                        <div className="text-sm opacity-90 mb-1">Баланс баллов</div>
                        <div className="text-5xl font-black tracking-tight">{card.currentPoints.toLocaleString()}</div>
                      </div>

                      <div className="flex items-center justify-between pt-4 border-t border-white/20">
                        <div>
                          <div className="text-xs opacity-75">Уровень</div>
                          <div className="font-semibold">{card.currentTier}</div>
                        </div>
                        <div className="text-sm opacity-75">
                          {card.lastUsedAt
                            ? `Использована ${new Date(card.lastUsedAt).toLocaleDateString('ru-RU')}`
                            : 'Не использована'
                          }
                        </div>
                      </div>
                    </div>
                  </motion.div>
                ))}
              </div>
            )}
          </div>
        )}

        {activeTab === 'ai' && (
          <div>
            <AIRecommendations />
          </div>
        )}

        {activeTab === 'green' && (
          <div>
            <GreenPointsDashboard />
          </div>
        )}

        {activeTab === 'referral' && (
          <div>
            <ReferralProgram />
          </div>
        )}

        {activeTab === 'history' && (
          <div>
            <h2 className="text-2xl font-bold mb-6">История операций</h2>
            <TransactionHistory />
          </div>
        )}

        {activeTab === 'profile' && (
          <div className="max-w-2xl mx-auto">
            <h2 className="text-2xl font-bold mb-6">Мой профиль</h2>
            <div className="card space-y-6">
              <div className="flex items-center space-x-4">
                <div className="w-20 h-20 rounded-full bg-gradient-to-br from-primary-500 to-accent-500 flex items-center justify-center text-white text-3xl font-bold">
                  {user?.firstName[0]}{user?.lastName[0]}
                </div>
                <div>
                  <h3 className="text-2xl font-bold">{user?.firstName} {user?.lastName}</h3>
                  <p className="text-slate-600">{user?.email}</p>
                </div>
              </div>

              <div className="space-y-4 pt-6 border-t">
                <div>
                  <label className="block text-sm font-semibold mb-2">Имя</label>
                  <input
                    type="text"
                    value={user?.firstName}
                    readOnly
                    className="input"
                  />
                </div>

                <div>
                  <label className="block text-sm font-semibold mb-2">Фамилия</label>
                  <input
                    type="text"
                    value={user?.lastName}
                    readOnly
                    className="input"
                  />
                </div>

                <div>
                  <label className="block text-sm font-semibold mb-2">Email</label>
                  <input
                    type="email"
                    value={user?.email}
                    readOnly
                    className="input"
                  />
                </div>

                <div>
                  <label className="block text-sm font-semibold mb-2">Телефон</label>
                  <input
                    type="tel"
                    value={user?.phoneNumber}
                    readOnly
                    className="input"
                  />
                </div>

                <motion.button
                  whileHover={{ scale: 1.02 }}
                  whileTap={{ scale: 0.98 }}
                  className="btn-secondary w-full flex items-center justify-center space-x-2"
                >
                  <Settings className="w-5 h-5" />
                  <span>Редактировать профиль</span>
                </motion.button>
              </div>
            </div>
          </div>
        )}
      </div>

      {/* QR Code Modal */}
      {selectedCard && (
        <motion.div
          initial={{ opacity: 0 }}
          animate={{ opacity: 1 }}
          onClick={() => setSelectedCard(null)}
          className="fixed inset-0 bg-black/50 backdrop-blur-sm z-50 flex items-center justify-center p-4"
        >
          <motion.div
            initial={{ scale: 0.9, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            onClick={(e) => e.stopPropagation()}
            className="card max-w-md w-full text-center"
          >
            <h3 className="text-2xl font-bold mb-2">{selectedCard.business.name}</h3>
            <p className="text-slate-600 mb-6">Покажите этот QR-код на кассе</p>
            <div className="bg-white p-8 rounded-2xl inline-block mb-6 shadow-2xl">
              <QRCode value={selectedCard.qrCode} size={250} />
            </div>
            <div className="text-sm text-slate-600 mb-2">Номер карты</div>
            <div className="font-mono text-xl font-bold mb-2">{selectedCard.cardNumber}</div>
            <div className="text-3xl font-black gradient-text mb-6">
              {selectedCard.currentPoints.toLocaleString()} баллов
            </div>

            <div className="space-y-3 mb-4">
              <AddToWalletButton cardId={selectedCard.id} variant="button" />
            </div>

            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={() => setSelectedCard(null)}
              className="btn-secondary w-full"
            >
              Закрыть
            </motion.button>
          </motion.div>
        </motion.div>
      )}
    </div>
  );
};

export default ImprovedDashboard;
