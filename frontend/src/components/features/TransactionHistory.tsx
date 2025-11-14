import { useEffect, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import {
  TrendingUp,
  TrendingDown,
  Calendar,
  Search,
  Filter,
  ArrowUpCircle,
  ArrowDownCircle,
  Gift
} from 'lucide-react';
import { transactionService, type Transaction } from '../../services/api';
import { toast } from 'sonner';

const TransactionHistory = () => {
  const [transactions, setTransactions] = useState<Transaction[]>([]);
  const [loading, setLoading] = useState(true);
  const [filter, setFilter] = useState<'all' | 'earn' | 'redeem'>('all');
  const [searchQuery, setSearchQuery] = useState('');

  useEffect(() => {
    loadTransactions();
  }, []);

  const loadTransactions = async () => {
    try {
      const data = await transactionService.getMy();
      setTransactions(data);
    } catch (error) {
      toast.error('Ошибка загрузки истории');
    } finally {
      setLoading(false);
    }
  };

  const filteredTransactions = transactions.filter(t => {
    const matchesFilter = filter === 'all' ||
      (filter === 'earn' && t.type === 0) ||
      (filter === 'redeem' && t.type === 1);

    const matchesSearch = t.description.toLowerCase().includes(searchQuery.toLowerCase());

    return matchesFilter && matchesSearch;
  });

  const getTransactionIcon = (type: number) => {
    switch(type) {
      case 0: return <ArrowUpCircle className="w-10 h-10 text-green-500" />;
      case 1: return <ArrowDownCircle className="w-10 h-10 text-red-500" />;
      case 4: return <Gift className="w-10 h-10 text-purple-500" />;
      default: return <TrendingUp className="w-10 h-10 text-blue-500" />;
    }
  };

  const getTransactionColor = (type: number) => {
    switch(type) {
      case 0: return 'text-green-600 bg-green-50';
      case 1: return 'text-red-600 bg-red-50';
      case 4: return 'text-purple-600 bg-purple-50';
      default: return 'text-blue-600 bg-blue-50';
    }
  };

  const getTypeLabel = (type: number) => {
    const labels = ['Начисление', 'Списание', 'Истечение', 'Корректировка', 'Бонус', 'Возврат'];
    return labels[type] || 'Операция';
  };

  if (loading) {
    return (
      <div className="text-center py-12">
        <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto"></div>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Filters */}
      <div className="card">
        <div className="flex flex-col md:flex-row gap-4">
          <div className="flex-1 relative">
            <Search className="absolute left-4 top-1/2 -translate-y-1/2 w-5 h-5 text-slate-400" />
            <input
              type="text"
              placeholder="Поиск по описанию..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="input pl-12 w-full"
            />
          </div>

          <div className="flex gap-2">
            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={() => setFilter('all')}
              className={`px-4 py-2 rounded-xl font-semibold transition-all ${
                filter === 'all'
                  ? 'bg-primary-600 text-white'
                  : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
              }`}
            >
              Все
            </motion.button>
            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={() => setFilter('earn')}
              className={`px-4 py-2 rounded-xl font-semibold transition-all ${
                filter === 'earn'
                  ? 'bg-green-600 text-white'
                  : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
              }`}
            >
              <TrendingUp className="w-4 h-4 inline mr-1" />
              Начисления
            </motion.button>
            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={() => setFilter('redeem')}
              className={`px-4 py-2 rounded-xl font-semibold transition-all ${
                filter === 'redeem'
                  ? 'bg-red-600 text-white'
                  : 'bg-slate-100 text-slate-700 hover:bg-slate-200'
              }`}
            >
              <TrendingDown className="w-4 h-4 inline mr-1" />
              Списания
            </motion.button>
          </div>
        </div>
      </div>

      {/* Transactions List */}
      {filteredTransactions.length === 0 ? (
        <div className="card text-center py-12">
          <Calendar className="w-16 h-16 text-slate-300 mx-auto mb-4" />
          <h3 className="text-xl font-semibold mb-2">Нет транзакций</h3>
          <p className="text-slate-600">
            {searchQuery ? 'Попробуйте изменить фильтр поиска' : 'Ваша история операций появится здесь'}
          </p>
        </div>
      ) : (
        <div className="space-y-3">
          <AnimatePresence>
            {filteredTransactions.map((transaction, index) => (
              <motion.div
                key={transaction.id}
                initial={{ opacity: 0, x: -20 }}
                animate={{ opacity: 1, x: 0 }}
                exit={{ opacity: 0, x: 20 }}
                transition={{ delay: index * 0.05 }}
                className="card hover:shadow-lg transition-shadow cursor-pointer"
              >
                <div className="flex items-center gap-4">
                  <div className={`w-16 h-16 rounded-xl flex items-center justify-center ${getTransactionColor(transaction.type)}`}>
                    {getTransactionIcon(transaction.type)}
                  </div>

                  <div className="flex-1">
                    <div className="flex items-center justify-between mb-1">
                      <h4 className="font-semibold text-lg">{transaction.description || getTypeLabel(transaction.type)}</h4>
                      <div className={`text-2xl font-bold ${transaction.type === 0 ? 'text-green-600' : 'text-red-600'}`}>
                        {transaction.type === 0 ? '+' : '-'}{transaction.points.toLocaleString()}
                      </div>
                    </div>

                    <div className="flex items-center justify-between text-sm">
                      <span className="text-slate-600">
                        {transaction.amount > 0 && `Сумма: ${transaction.amount.toLocaleString()} ₽`}
                      </span>
                      <span className="text-slate-500">
                        {new Date(transaction.createdAt).toLocaleDateString('ru-RU', {
                          day: 'numeric',
                          month: 'long',
                          year: 'numeric',
                          hour: '2-digit',
                          minute: '2-digit'
                        })}
                      </span>
                    </div>
                  </div>
                </div>
              </motion.div>
            ))}
          </AnimatePresence>
        </div>
      )}
    </div>
  );
};

export default TransactionHistory;
