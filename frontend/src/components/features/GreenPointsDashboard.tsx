import { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { Leaf, Award, TreePine, Wind, CheckCircle, Lock } from 'lucide-react';
import { greenPointsService } from '../../services/api';

interface EcoAchievement {
  name: string;
  description: string;
  icon: string;
  isUnlocked: boolean;
  unlockedAt?: string;
}

interface GreenPoints {
  totalGreenPoints: number;
  co2Saved: number;
  ecoFriendlyPurchases: number;
  level: string;
  achievements: EcoAchievement[];
}

export function GreenPointsDashboard() {
  const [greenPoints, setGreenPoints] = useState<GreenPoints | null>(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadGreenPoints();
  }, []);

  const loadGreenPoints = async () => {
    try {
      setLoading(true);
      const data = await greenPointsService.getGreenPoints();
      setGreenPoints(data);
    } catch (error) {
      console.error('Failed to load green points:', error);
    } finally {
      setLoading(false);
    }
  };

  const getLevelColor = (level: string) => {
    if (level.includes('Герой')) return 'from-green-600 to-emerald-700';
    if (level.includes('Чемпион')) return 'from-green-500 to-emerald-600';
    if (level.includes('Друг')) return 'from-lime-500 to-green-600';
    if (level.includes('Новичок')) return 'from-lime-400 to-green-500';
    return 'from-teal-400 to-green-500';
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center p-8">
        <motion.div
          animate={{ rotate: 360 }}
          transition={{ duration: 2, repeat: Infinity, ease: 'linear' }}
        >
          <Leaf className="w-8 h-8 text-green-500" />
        </motion.div>
      </div>
    );
  }

  if (!greenPoints) {
    return (
      <div className="text-center p-8 bg-gradient-to-br from-green-50 to-emerald-50 rounded-2xl">
        <Leaf className="w-12 h-12 text-green-500 mx-auto mb-4" />
        <p className="text-gray-600">Не удалось загрузить данные</p>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <motion.div
        initial={{ opacity: 0, y: -20 }}
        animate={{ opacity: 1, y: 0 }}
        className="text-center"
      >
        <div className="inline-flex items-center gap-3 mb-2">
          <motion.div
            animate={{
              rotate: [0, 5, -5, 0],
            }}
            transition={{ duration: 2, repeat: Infinity }}
          >
            <Leaf className="w-10 h-10 text-green-500" />
          </motion.div>
          <h2 className="text-3xl font-bold text-gray-900">
            Green Points 💜
          </h2>
        </div>
        <p className="text-gray-600">
          Эко-баллы за заботу о планете
        </p>
      </motion.div>

      {/* Main Stats Card */}
      <motion.div
        initial={{ opacity: 0, scale: 0.95 }}
        animate={{ opacity: 1, scale: 1 }}
        className={`relative overflow-hidden rounded-3xl bg-gradient-to-br ${getLevelColor(greenPoints.level)} p-8 text-white shadow-2xl`}
      >
        {/* Background decoration */}
        <div className="absolute top-0 right-0 opacity-10">
          <TreePine className="w-64 h-64 -mr-16 -mt-16" />
        </div>

        <div className="relative z-10">
          {/* Level Badge */}
          <motion.div
            initial={{ scale: 0 }}
            animate={{ scale: 1 }}
            transition={{ delay: 0.2, type: 'spring' }}
            className="inline-flex items-center gap-2 px-4 py-2 bg-white/20 backdrop-blur-sm rounded-full mb-6"
          >
            <Award className="w-5 h-5" />
            <span className="font-bold text-lg">{greenPoints.level}</span>
          </motion.div>

          {/* Points Display */}
          <div className="grid grid-cols-3 gap-4 mb-6">
            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.3 }}
              className="text-center"
            >
              <div className="text-4xl font-bold mb-1">
                {greenPoints.totalGreenPoints.toLocaleString('ru-RU', { maximumFractionDigits: 0 })}
              </div>
              <div className="text-sm opacity-90">Эко-баллов</div>
            </motion.div>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.4 }}
              className="text-center"
            >
              <div className="text-4xl font-bold mb-1">
                {greenPoints.co2Saved.toLocaleString('ru-RU', { maximumFractionDigits: 1 })}
              </div>
              <div className="text-sm opacity-90">кг CO₂ сохранено</div>
            </motion.div>

            <motion.div
              initial={{ opacity: 0, y: 20 }}
              animate={{ opacity: 1, y: 0 }}
              transition={{ delay: 0.5 }}
              className="text-center"
            >
              <div className="text-4xl font-bold mb-1">
                {greenPoints.ecoFriendlyPurchases}
              </div>
              <div className="text-sm opacity-90">Эко-покупок</div>
            </motion.div>
          </div>

          {/* Impact Message */}
          <motion.div
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            transition={{ delay: 0.6 }}
            className="flex items-center gap-3 p-4 bg-white/10 backdrop-blur-sm rounded-xl"
          >
            <Wind className="w-6 h-6 flex-shrink-0" />
            <p className="text-sm">
              Вы помогаете планете! Это эквивалентно{' '}
              <strong>{Math.floor(greenPoints.co2Saved / 20)} деревьям</strong>, которые растут год.
            </p>
          </motion.div>
        </div>

        {/* Animated particles */}
        <motion.div
          animate={{
            y: [0, -10, 0],
            opacity: [0.3, 0.6, 0.3],
          }}
          transition={{ duration: 3, repeat: Infinity }}
          className="absolute bottom-10 left-10 w-4 h-4 bg-white rounded-full"
        />
        <motion.div
          animate={{
            y: [0, -15, 0],
            opacity: [0.2, 0.5, 0.2],
          }}
          transition={{ duration: 4, repeat: Infinity, delay: 1 }}
          className="absolute bottom-20 right-20 w-3 h-3 bg-white rounded-full"
        />
      </motion.div>

      {/* Achievements */}
      <div>
        <h3 className="text-xl font-bold text-gray-900 mb-4 flex items-center gap-2">
          <Award className="w-6 h-6 text-yellow-500" />
          Достижения
        </h3>

        <div className="grid grid-cols-1 md:grid-cols-2 gap-4">
          {greenPoints.achievements.map((achievement, index) => (
            <motion.div
              key={index}
              initial={{ opacity: 0, x: -20 }}
              animate={{ opacity: 1, x: 0 }}
              transition={{ delay: 0.7 + index * 0.1 }}
              className={`relative p-4 rounded-2xl border-2 transition-all duration-300 ${
                achievement.isUnlocked
                  ? 'bg-gradient-to-br from-green-50 to-emerald-50 border-green-300 shadow-sm'
                  : 'bg-gray-50 border-gray-200 opacity-60'
              }`}
            >
              <div className="flex items-start gap-4">
                {/* Icon */}
                <div className="flex-shrink-0">
                  <motion.div
                    whileHover={achievement.isUnlocked ? { scale: 1.1, rotate: 5 } : {}}
                    className={`w-14 h-14 flex items-center justify-center rounded-xl text-3xl ${
                      achievement.isUnlocked
                        ? 'bg-white shadow-md'
                        : 'bg-gray-200'
                    }`}
                  >
                    {achievement.icon}
                  </motion.div>
                </div>

                {/* Content */}
                <div className="flex-1 min-w-0">
                  <div className="flex items-start justify-between mb-1">
                    <h4 className="font-semibold text-gray-900">
                      {achievement.name}
                    </h4>
                    {achievement.isUnlocked ? (
                      <CheckCircle className="w-5 h-5 text-green-500 flex-shrink-0" />
                    ) : (
                      <Lock className="w-5 h-5 text-gray-400 flex-shrink-0" />
                    )}
                  </div>
                  <p className="text-sm text-gray-600 mb-2">
                    {achievement.description}
                  </p>
                  {achievement.isUnlocked && achievement.unlockedAt && (
                    <p className="text-xs text-green-600">
                      Получено: {new Date(achievement.unlockedAt).toLocaleDateString('ru-RU')}
                    </p>
                  )}
                </div>
              </div>

              {/* Unlock animation */}
              {achievement.isUnlocked && (
                <motion.div
                  initial={{ scale: 0, opacity: 0 }}
                  animate={{ scale: [0, 1.2, 1], opacity: [0, 1, 0] }}
                  transition={{ duration: 1, repeat: Infinity, repeatDelay: 3 }}
                  className="absolute top-2 right-2 w-6 h-6 bg-yellow-400 rounded-full"
                />
              )}
            </motion.div>
          ))}
        </div>
      </div>

      {/* Call to Action */}
      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ delay: 1 }}
        className="text-center p-6 bg-gradient-to-r from-green-100 to-emerald-100 rounded-2xl"
      >
        <Leaf className="w-8 h-8 text-green-600 mx-auto mb-3" />
        <h4 className="text-lg font-semibold text-gray-900 mb-2">
          Как получить больше эко-баллов?
        </h4>
        <ul className="text-sm text-gray-700 space-y-2 max-w-md mx-auto">
          <li>♻️ Покупайте товары с эко-маркировкой (+50% баллов)</li>
          <li>🛍️ Используйте многоразовые пакеты (+10 баллов)</li>
          <li>🚌 Приезжайте на общественном транспорте (+20 баллов)</li>
        </ul>
      </motion.div>
    </div>
  );
}
