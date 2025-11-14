import { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { useNavigate } from 'react-router-dom';
import { Sparkles, CreditCard, TrendingUp, Gift, LogOut, Plus, QrCode } from 'lucide-react';
import { useAuthStore } from '../stores/authStore';
import { loyaltyCardService } from '../services/api';
import type { LoyaltyCard } from '../types';
import { toast } from 'sonner';
import QRCode from 'qrcode.react';

const DashboardPage = () => {
  const { user, logout, isAuthenticated } = useAuthStore();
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
              <div className="text-right">
                <div className="text-sm text-slate-600">Добро пожаловать,</div>
                <div className="font-semibold">{user?.firstName} {user?.lastName}</div>
              </div>
              <motion.button
                whileHover={{ scale: 1.05 }}
                whileTap={{ scale: 0.95 }}
                onClick={handleLogout}
                className="btn-secondary flex items-center space-x-2"
              >
                <LogOut className="w-5 h-5" />
                <span>Выйти</span>
              </motion.button>
            </div>
          </div>
        </div>
      </div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        {/* Stats */}
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-12">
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
                <div className="text-slate-600">Всего баллов</div>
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
                <div className="text-2xl font-bold">
                  {cards.reduce((sum, card) => sum + card.totalEarnedPoints, 0).toLocaleString()}
                </div>
                <div className="text-slate-600">Накоплено за все время</div>
              </div>
            </div>
          </motion.div>
        </div>

        {/* Cards */}
        <div className="mb-6 flex justify-between items-center">
          <h2 className="text-2xl font-bold">Мои карты лояльности</h2>
          <motion.button
            whileHover={{ scale: 1.05 }}
            whileTap={{ scale: 0.95 }}
            className="btn-primary flex items-center space-x-2"
          >
            <Plus className="w-5 h-5" />
            <span>Добавить карту</span>
          </motion.button>
        </div>

        {loading ? (
          <div className="text-center py-12">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto"></div>
          </div>
        ) : cards.length === 0 ? (
          <div className="card text-center py-12">
            <CreditCard className="w-16 h-16 text-slate-300 mx-auto mb-4" />
            <h3 className="text-xl font-semibold mb-2">У вас пока нет карт</h3>
            <p className="text-slate-600 mb-6">Добавьте первую карту лояльности</p>
            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              className="btn-primary"
            >
              Добавить карту
            </motion.button>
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
                className="card cursor-pointer bg-gradient-to-br from-primary-500 to-accent-500 text-white"
                onClick={() => setSelectedCard(card)}
              >
                <div className="flex justify-between items-start mb-4">
                  <div>
                    <div className="text-sm opacity-90">Карта лояльности</div>
                    <div className="text-2xl font-bold">{card.business.name}</div>
                  </div>
                  <div className="w-12 h-12 bg-white/20 rounded-xl flex items-center justify-center">
                    <CreditCard className="w-6 h-6" />
                  </div>
                </div>

                <div className="mb-4">
                  <div className="text-sm opacity-90">Баланс баллов</div>
                  <div className="text-4xl font-black">{card.currentPoints.toLocaleString()}</div>
                </div>

                <div className="flex items-center justify-between">
                  <div className="text-sm opacity-90">
                    Уровень: <span className="font-semibold">{card.currentTier}</span>
                  </div>
                  <QrCode className="w-8 h-8" />
                </div>
              </motion.div>
            ))}
          </div>
        )}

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
              <h3 className="text-2xl font-bold mb-4">{selectedCard.business.name}</h3>
              <div className="bg-white p-6 rounded-xl inline-block mb-4">
                <QRCode value={selectedCard.qrCode} size={200} />
              </div>
              <div className="text-sm text-slate-600 mb-2">Номер карты</div>
              <div className="font-mono text-lg font-bold mb-6">{selectedCard.cardNumber}</div>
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
    </div>
  );
};

export default DashboardPage;
