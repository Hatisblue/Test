import { useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Wallet, Check, AlertCircle, Smartphone } from 'lucide-react';
import { walletService } from '../../services/api';

interface AddToWalletButtonProps {
  cardId: string;
  variant?: 'button' | 'icon';
}

export function AddToWalletButton({ cardId, variant = 'button' }: AddToWalletButtonProps) {
  const [isOpen, setIsOpen] = useState(false);
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleAddToWallet = async (type: 'apple' | 'google' | 'huawei') => {
    try {
      setLoading(true);
      setError(null);

      let result;
      if (type === 'apple') {
        result = await walletService.addToAppleWallet(cardId);
      } else {
        // Google и Huawei используют одинаковый формат
        result = await walletService.addToGoogleWallet(cardId);
      }

      // Открываем URL для добавления в кошелек
      if (result.passUrl) {
        window.open(result.passUrl, '_blank');
        setSuccess(true);
        setTimeout(() => {
          setSuccess(false);
          setIsOpen(false);
        }, 2000);
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Ошибка при добавлении в кошелек');
    } finally {
      setLoading(false);
    }
  };

  const detectPlatform = () => {
    const userAgent = navigator.userAgent.toLowerCase();
    if (/iphone|ipad|ipod/.test(userAgent)) return 'apple';
    if (/huawei/.test(userAgent)) return 'huawei';
    if (/android/.test(userAgent)) return 'google';
    return null;
  };

  const handleQuickAdd = async () => {
    const platform = detectPlatform();
    if (platform) {
      await handleAddToWallet(platform);
    } else {
      setIsOpen(true);
    }
  };

  if (variant === 'icon') {
    return (
      <>
        <motion.button
          whileHover={{ scale: 1.05 }}
          whileTap={{ scale: 0.95 }}
          onClick={() => setIsOpen(true)}
          className="p-2 bg-white hover:bg-gray-50 rounded-xl shadow-sm border border-gray-200 transition-colors"
          title="Добавить в кошелек"
        >
          <Wallet className="w-5 h-5 text-gray-700" />
        </motion.button>

        <WalletModal
          isOpen={isOpen}
          onClose={() => setIsOpen(false)}
          onAddToWallet={handleAddToWallet}
          loading={loading}
          success={success}
          error={error}
        />
      </>
    );
  }

  return (
    <>
      <motion.button
        whileHover={{ scale: 1.02 }}
        whileTap={{ scale: 0.98 }}
        onClick={handleQuickAdd}
        className="flex items-center justify-center gap-2 w-full px-4 py-3 bg-gradient-to-r from-sky-500 to-blue-600 hover:from-sky-600 hover:to-blue-700 text-white rounded-xl font-medium shadow-md transition-all duration-300"
      >
        <Wallet className="w-5 h-5" />
        Добавить в кошелек
      </motion.button>

      <WalletModal
        isOpen={isOpen}
        onClose={() => setIsOpen(false)}
        onAddToWallet={handleAddToWallet}
        loading={loading}
        success={success}
        error={error}
      />
    </>
  );
}

interface WalletModalProps {
  isOpen: boolean;
  onClose: () => void;
  onAddToWallet: (type: 'apple' | 'google' | 'huawei') => Promise<void>;
  loading: boolean;
  success: boolean;
  error: string | null;
}

function WalletModal({ isOpen, onClose, onAddToWallet, loading, success, error }: WalletModalProps) {
  const walletTypes = [
    {
      id: 'apple' as const,
      name: 'Apple Wallet',
      icon: '🍎',
      description: 'iPhone, iPad, Apple Watch',
      gradient: 'from-gray-800 to-gray-900',
    },
    {
      id: 'google' as const,
      name: 'Google Wallet',
      icon: '📱',
      description: 'Android устройства',
      gradient: 'from-blue-500 to-blue-600',
    },
    {
      id: 'huawei' as const,
      name: 'Huawei Wallet',
      icon: '📲',
      description: 'Huawei устройства',
      gradient: 'from-red-500 to-red-600',
    },
  ];

  return (
    <AnimatePresence>
      {isOpen && (
        <>
          {/* Backdrop */}
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            exit={{ opacity: 0 }}
            onClick={onClose}
            className="fixed inset-0 bg-black/50 backdrop-blur-sm z-40"
          />

          {/* Modal */}
          <motion.div
            initial={{ opacity: 0, scale: 0.95, y: 20 }}
            animate={{ opacity: 1, scale: 1, y: 0 }}
            exit={{ opacity: 0, scale: 0.95, y: 20 }}
            className="fixed inset-x-4 top-1/2 -translate-y-1/2 md:inset-x-auto md:left-1/2 md:-translate-x-1/2 md:w-full md:max-w-md bg-white rounded-3xl shadow-2xl z-50 overflow-hidden"
          >
            <div className="p-6">
              {/* Header */}
              <div className="flex items-center gap-3 mb-6">
                <div className="p-3 bg-gradient-to-br from-sky-100 to-blue-100 rounded-2xl">
                  <Wallet className="w-6 h-6 text-sky-600" />
                </div>
                <div>
                  <h3 className="text-xl font-bold text-gray-900">
                    Выберите кошелек
                  </h3>
                  <p className="text-sm text-gray-600">
                    Добавьте карту в ваш цифровой кошелек
                  </p>
                </div>
              </div>

              {/* Success Message */}
              <AnimatePresence>
                {success && (
                  <motion.div
                    initial={{ opacity: 0, y: -10 }}
                    animate={{ opacity: 1, y: 0 }}
                    exit={{ opacity: 0, y: -10 }}
                    className="mb-4 p-4 bg-green-50 border border-green-200 rounded-2xl flex items-center gap-3"
                  >
                    <Check className="w-5 h-5 text-green-600 flex-shrink-0" />
                    <p className="text-sm text-green-800">
                      Карта успешно добавлена в кошелек!
                    </p>
                  </motion.div>
                )}
              </AnimatePresence>

              {/* Error Message */}
              <AnimatePresence>
                {error && (
                  <motion.div
                    initial={{ opacity: 0, y: -10 }}
                    animate={{ opacity: 1, y: 0 }}
                    exit={{ opacity: 0, y: -10 }}
                    className="mb-4 p-4 bg-red-50 border border-red-200 rounded-2xl flex items-center gap-3"
                  >
                    <AlertCircle className="w-5 h-5 text-red-600 flex-shrink-0" />
                    <p className="text-sm text-red-800">{error}</p>
                  </motion.div>
                )}
              </AnimatePresence>

              {/* Wallet Options */}
              <div className="space-y-3 mb-6">
                {walletTypes.map((wallet, index) => (
                  <motion.button
                    key={wallet.id}
                    initial={{ opacity: 0, x: -20 }}
                    animate={{ opacity: 1, x: 0 }}
                    transition={{ delay: index * 0.1 }}
                    whileHover={{ scale: 1.02 }}
                    whileTap={{ scale: 0.98 }}
                    onClick={() => onAddToWallet(wallet.id)}
                    disabled={loading}
                    className={`w-full p-4 bg-gradient-to-r ${wallet.gradient} text-white rounded-2xl shadow-lg hover:shadow-xl transition-all duration-300 disabled:opacity-50 disabled:cursor-not-allowed`}
                  >
                    <div className="flex items-center gap-4">
                      <div className="text-3xl">{wallet.icon}</div>
                      <div className="flex-1 text-left">
                        <div className="font-semibold">{wallet.name}</div>
                        <div className="text-sm opacity-90">{wallet.description}</div>
                      </div>
                      <Smartphone className="w-5 h-5 opacity-75" />
                    </div>
                  </motion.button>
                ))}
              </div>

              {/* Cancel Button */}
              <motion.button
                whileHover={{ scale: 1.02 }}
                whileTap={{ scale: 0.98 }}
                onClick={onClose}
                className="w-full px-4 py-3 bg-gray-100 hover:bg-gray-200 text-gray-800 rounded-xl font-medium transition-colors"
              >
                Отмена
              </motion.button>
            </div>
          </motion.div>
        </>
      )}
    </AnimatePresence>
  );
}
