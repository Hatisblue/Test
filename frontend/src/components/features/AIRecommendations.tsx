import { useEffect, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Sparkles, TrendingUp, Gift, AlertCircle, Target, Store } from 'lucide-react';
import { aiRecommendationService } from '../../services/api';

interface AIRecommendation {
  title: string;
  description: string;
  actionText: string;
  type: string;
  points?: number;
  businessId?: string;
  createdAt: string;
}

export function AIRecommendations() {
  const [recommendations, setRecommendations] = useState<AIRecommendation[]>([]);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadRecommendations();
  }, []);

  const loadRecommendations = async () => {
    try {
      setLoading(true);
      const data = await aiRecommendationService.getRecommendations();
      setRecommendations(data);
    } catch (error) {
      console.error('Failed to load AI recommendations:', error);
    } finally {
      setLoading(false);
    }
  };

  const getIconByType = (type: string) => {
    switch (type) {
      case 'expiring':
        return <AlertCircle className="w-6 h-6 text-red-500" />;
      case 'spend':
        return <TrendingUp className="w-6 h-6 text-green-500" />;
      case 'challenge':
        return <Target className="w-6 h-6 text-purple-500" />;
      case 'earn':
        return <Store className="w-6 h-6 text-blue-500" />;
      default:
        return <Gift className="w-6 h-6 text-gray-500" />;
    }
  };

  const getGradientByType = (type: string) => {
    switch (type) {
      case 'expiring':
        return 'from-red-500/10 to-orange-500/10';
      case 'spend':
        return 'from-green-500/10 to-emerald-500/10';
      case 'challenge':
        return 'from-purple-500/10 to-pink-500/10';
      case 'earn':
        return 'from-blue-500/10 to-cyan-500/10';
      default:
        return 'from-gray-500/10 to-slate-500/10';
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center p-8">
        <motion.div
          animate={{ rotate: 360 }}
          transition={{ duration: 1, repeat: Infinity, ease: 'linear' }}
        >
          <Sparkles className="w-8 h-8 text-sky-500" />
        </motion.div>
      </div>
    );
  }

  if (recommendations.length === 0) {
    return (
      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        className="text-center p-8 bg-gradient-to-br from-sky-50 to-blue-50 rounded-2xl"
      >
        <Sparkles className="w-12 h-12 text-sky-500 mx-auto mb-4" />
        <h3 className="text-lg font-semibold text-gray-800 mb-2">
          🤖 AI изучает ваши привычки
        </h3>
        <p className="text-gray-600">
          Совершите несколько покупок, и я подскажу, как получить максимум от программ лояльности!
        </p>
      </motion.div>
    );
  }

  return (
    <div className="space-y-4">
      {/* Header */}
      <motion.div
        initial={{ opacity: 0, y: -20 }}
        animate={{ opacity: 1, y: 0 }}
        className="flex items-center gap-3 mb-6"
      >
        <div className="relative">
          <Sparkles className="w-8 h-8 text-sky-500" />
          <motion.div
            animate={{
              scale: [1, 1.2, 1],
              opacity: [0.5, 0.8, 0.5],
            }}
            transition={{ duration: 2, repeat: Infinity }}
            className="absolute inset-0 bg-sky-500 rounded-full blur-lg"
          />
        </div>
        <div>
          <h2 className="text-2xl font-bold text-gray-900">
            AI Smart Rewards 💜
          </h2>
          <p className="text-sm text-gray-600">
            Персональные рекомендации на основе ваших покупок
          </p>
        </div>
      </motion.div>

      {/* Recommendations List */}
      <AnimatePresence mode="popLayout">
        {recommendations.map((rec, index) => (
          <motion.div
            key={index}
            initial={{ opacity: 0, x: -20 }}
            animate={{ opacity: 1, x: 0 }}
            exit={{ opacity: 0, x: 20 }}
            transition={{ delay: index * 0.1 }}
            className={`relative overflow-hidden rounded-2xl bg-gradient-to-br ${getGradientByType(rec.type)} border border-gray-200 hover:border-sky-300 transition-all duration-300 hover:shadow-lg`}
          >
            <div className="p-6">
              <div className="flex items-start gap-4">
                {/* Icon */}
                <div className="flex-shrink-0">
                  <motion.div
                    whileHover={{ scale: 1.1, rotate: 5 }}
                    className="p-3 bg-white rounded-xl shadow-sm"
                  >
                    {getIconByType(rec.type)}
                  </motion.div>
                </div>

                {/* Content */}
                <div className="flex-1 min-w-0">
                  <h3 className="text-lg font-semibold text-gray-900 mb-1">
                    {rec.title}
                  </h3>
                  <p className="text-gray-700 mb-3">
                    {rec.description}
                  </p>

                  {rec.points && (
                    <div className="inline-flex items-center gap-2 px-3 py-1 bg-white/80 rounded-full text-sm font-medium text-gray-700 mb-3">
                      <Sparkles className="w-4 h-4 text-sky-500" />
                      {rec.points.toLocaleString('ru-RU')} баллов
                    </div>
                  )}

                  {/* Action Button */}
                  <motion.button
                    whileHover={{ scale: 1.05 }}
                    whileTap={{ scale: 0.95 }}
                    className="inline-flex items-center gap-2 px-4 py-2 bg-sky-500 hover:bg-sky-600 text-white rounded-xl font-medium transition-colors shadow-sm"
                  >
                    {rec.actionText}
                  </motion.button>
                </div>
              </div>
            </div>

            {/* Decorative gradient */}
            <motion.div
              initial={{ x: '-100%' }}
              animate={{ x: '100%' }}
              transition={{ duration: 3, repeat: Infinity, ease: 'linear' }}
              className="absolute top-0 left-0 h-full w-1/3 bg-gradient-to-r from-transparent via-white/20 to-transparent"
            />
          </motion.div>
        ))}
      </AnimatePresence>
    </div>
  );
}
