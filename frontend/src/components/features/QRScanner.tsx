import { useState } from 'react';
import { motion } from 'framer-motion';
import { QrCode, Scan, CheckCircle, XCircle, DollarSign } from 'lucide-react';
import { transactionService } from '../../services/api';
import { toast } from 'sonner';

interface Props {
  onSuccess?: () => void;
}

const QRScanner = ({ onSuccess }: Props) => {
  const [cardNumber, setCardNumber] = useState('');
  const [amount, setAmount] = useState('');
  const [loading, setLoading] = useState(false);
  const [success, setSuccess] = useState(false);

  const handleScan = async () => {
    if (!cardNumber || !amount) {
      toast.error('Заполните все поля');
      return;
    }

    setLoading(true);

    try {
      // В реальности здесь будет вызов API с ID карты из QR-кода
      await transactionService.create({
        loyaltyCardId: cardNumber,
        type: 0, // Earn
        amount: parseFloat(amount),
        description: `Покупка на сумму ${amount} ₽`
      });

      setSuccess(true);
      toast.success('Баллы успешно начислены!');

      setTimeout(() => {
        setCardNumber('');
        setAmount('');
        setSuccess(false);
        onSuccess?.();
      }, 2000);
    } catch (error: any) {
      toast.error(error.response?.data?.message || 'Ошибка начисления баллов');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="max-w-md mx-auto">
      <div className="card">
        <div className="text-center mb-6">
          <div className="w-20 h-20 mx-auto mb-4 rounded-2xl bg-gradient-to-br from-primary-500 to-accent-500 flex items-center justify-center">
            <QrCode className="w-10 h-10 text-white" />
          </div>
          <h3 className="text-2xl font-bold mb-2">Сканировать QR-код</h3>
          <p className="text-slate-600">Отсканируйте карту клиента для начисления баллов</p>
        </div>

        {success ? (
          <motion.div
            initial={{ scale: 0.8, opacity: 0 }}
            animate={{ scale: 1, opacity: 1 }}
            className="text-center py-8"
          >
            <CheckCircle className="w-20 h-20 text-green-500 mx-auto mb-4" />
            <h4 className="text-2xl font-bold text-green-600">Успешно!</h4>
            <p className="text-slate-600">Баллы начислены на карту</p>
          </motion.div>
        ) : (
          <div className="space-y-4">
            <div>
              <label className="block text-sm font-semibold mb-2">
                Номер карты / QR-код
              </label>
              <div className="relative">
                <Scan className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
                <input
                  type="text"
                  value={cardNumber}
                  onChange={(e) => setCardNumber(e.target.value)}
                  className="input pl-12"
                  placeholder="LC1234567890"
                />
              </div>
            </div>

            <div>
              <label className="block text-sm font-semibold mb-2">
                Сумма покупки (₽)
              </label>
              <div className="relative">
                <DollarSign className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
                <input
                  type="number"
                  value={amount}
                  onChange={(e) => setAmount(e.target.value)}
                  className="input pl-12"
                  placeholder="1000"
                  min="0"
                  step="0.01"
                />
              </div>
            </div>

            <motion.button
              whileHover={{ scale: 1.02 }}
              whileTap={{ scale: 0.98 }}
              onClick={handleScan}
              disabled={loading}
              className="btn-primary w-full flex items-center justify-center space-x-2"
            >
              {loading ? (
                <>
                  <div className="animate-spin rounded-full h-5 w-5 border-b-2 border-white"></div>
                  <span>Обработка...</span>
                </>
              ) : (
                <>
                  <Scan className="w-5 h-5" />
                  <span>Начислить баллы</span>
                </>
              )}
            </motion.button>

            <div className="text-center text-sm text-slate-600">
              <p>Или используйте камеру для сканирования QR-кода</p>
            </div>
          </div>
        )}
      </div>

      <div className="card mt-6 bg-gradient-to-br from-blue-50 to-purple-50 border-2 border-blue-200">
        <div className="flex items-start space-x-3">
          <div className="w-8 h-8 rounded-lg bg-blue-500 flex items-center justify-center flex-shrink-0">
            <span className="text-white font-bold">💡</span>
          </div>
          <div className="text-sm">
            <p className="font-semibold mb-1">Как это работает?</p>
            <ul className="text-slate-700 space-y-1">
              <li>• Клиент показывает QR-код карты</li>
              <li>• Введите сумму покупки</li>
              <li>• Баллы начисляются автоматически</li>
            </ul>
          </div>
        </div>
      </div>
    </div>
  );
};

export default QRScanner;
