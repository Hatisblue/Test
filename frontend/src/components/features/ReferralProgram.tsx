import { useEffect, useState } from 'react';
import { motion } from 'framer-motion';
import { Gift, Users, Copy, Check, Share2, TrendingUp, Award, ExternalLink } from 'lucide-react';
import { referralService } from '../../services/api';
import { toast } from 'sonner';

interface ReferralData {
  code: string;
  timesUsed: number;
  maxUses: number;
  bonusForReferrer: number;
  bonusForReferred: number;
  expiresAt?: string;
  isActive: boolean;
  shareUrl: string;
}

interface ReferralStats {
  hasReferralCode: boolean;
  code: string;
  totalReferrals: number;
  recentReferrals: number;
  totalBonusEarned: number;
  bonusPerReferral: number;
  usageLimit: number;
  timesUsed: number;
  expiresAt?: string;
  topReferrals: Array<{
    userName: string;
    joinedAt: string;
    bonusAwarded: number;
  }>;
}

export function ReferralProgram() {
  const [referralData, setReferralData] = useState<ReferralData | null>(null);
  const [stats, setStats] = useState<ReferralStats | null>(null);
  const [loading, setLoading] = useState(true);
  const [copied, setCopied] = useState(false);

  useEffect(() => {
    loadReferralData();
  }, []);

  const loadReferralData = async () => {
    try {
      setLoading(true);
      const [data, statsData] = await Promise.all([
        referralService.getMyCode(),
        referralService.getStatistics()
      ]);
      setReferralData(data);
      setStats(statsData);
    } catch (error) {
      console.error('Failed to load referral data:', error);
      toast.error('Ошибка загрузки реферальной программы');
    } finally {
      setLoading(false);
    }
  };

  const copyCode = () => {
    if (referralData) {
      navigator.clipboard.writeText(referralData.code);
      setCopied(true);
      toast.success('Код скопирован!');
      setTimeout(() => setCopied(false), 2000);
    }
  };

  const copyShareUrl = () => {
    if (referralData) {
      navigator.clipboard.writeText(referralData.shareUrl);
      toast.success('Ссылка скопирована!');
    }
  };

  const shareViaNavigator = async () => {
    if (referralData && navigator.share) {
      try {
        await navigator.share({
          title: 'Присоединяйся к Loyalty Cards!',
          text: `Используй мой реферальный код ${referralData.code} и получи ${referralData.bonusForReferred} бонусных баллов! 🎁`,
          url: referralData.shareUrl
        });
      } catch (error) {
        console.log('Share cancelled');
      }
    } else {
      copyShareUrl();
    }
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center p-8">
        <motion.div
          animate={{ rotate: 360 }}
          transition={{ duration: 1, repeat: Infinity, ease: 'linear' }}
        >
          <Gift className="w-8 h-8 text-purple-500" />
        </motion.div>
      </div>
    );
  }

  if (!referralData) {
    return (
      <div className="text-center p-8 bg-gradient-to-br from-purple-50 to-pink-50 rounded-2xl">
        <Gift className="w-12 h-12 text-purple-500 mx-auto mb-4" />
        <p className="text-gray-600">Не удалось загрузить реферальную программу</p>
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
              rotate: [0, 10, -10, 0],
            }}
            transition={{ duration: 2, repeat: Infinity }}
          >
            <Gift className="w-10 h-10 text-purple-500" />
          </motion.div>
          <h2 className="text-3xl font-bold text-gray-900">
            Приведи друга 🎁
          </h2>
        </div>
        <p className="text-gray-600">
          Делись с друзьями и получай бонусы вместе!
        </p>
      </motion.div>

      {/* Main Referral Card */}
      <motion.div
        initial={{ opacity: 0, scale: 0.95 }}
        animate={{ opacity: 1, scale: 1 }}
        className="relative overflow-hidden rounded-3xl bg-gradient-to-br from-purple-500 via-purple-600 to-pink-600 p-8 text-white shadow-2xl"
      >
        {/* Background decoration */}
        <div className="absolute top-0 right-0 opacity-10">
          <Users className="w-64 h-64 -mr-16 -mt-16" />
        </div>

        <div className="relative z-10">
          <div className="text-sm opacity-90 mb-2">Твой реферальный код</div>

          {/* Code Display */}
          <div className="flex items-center gap-4 mb-6">
            <div className="flex-1 bg-white/20 backdrop-blur-sm rounded-2xl p-4">
              <div className="text-4xl font-black tracking-widest text-center">
                {referralData.code}
              </div>
            </div>

            <motion.button
              whileHover={{ scale: 1.05 }}
              whileTap={{ scale: 0.95 }}
              onClick={copyCode}
              className="p-4 bg-white/20 backdrop-blur-sm rounded-xl hover:bg-white/30 transition-colors"
            >
              {copied ? (
                <Check className="w-6 h-6" />
              ) : (
                <Copy className="w-6 h-6" />
              )}
            </motion.button>
          </div>

          {/* Bonus Info */}
          <div className="grid grid-cols-2 gap-4 mb-6">
            <div className="p-4 bg-white/10 backdrop-blur-sm rounded-xl">
              <div className="text-sm opacity-90 mb-1">Ты получишь</div>
              <div className="text-2xl font-bold">+{referralData.bonusForReferrer}</div>
              <div className="text-xs opacity-75">баллов за друга</div>
            </div>
            <div className="p-4 bg-white/10 backdrop-blur-sm rounded-xl">
              <div className="text-sm opacity-90 mb-1">Друг получит</div>
              <div className="text-2xl font-bold">+{referralData.bonusForReferred}</div>
              <div className="text-xs opacity-75">приветственных баллов</div>
            </div>
          </div>

          {/* Share Button */}
          <motion.button
            whileHover={{ scale: 1.02 }}
            whileTap={{ scale: 0.98 }}
            onClick={shareViaNavigator}
            className="w-full flex items-center justify-center gap-2 px-6 py-4 bg-white text-purple-600 rounded-xl font-bold shadow-lg hover:shadow-xl transition-all"
          >
            <Share2 className="w-5 h-5" />
            Поделиться с друзьями
          </motion.button>

          {/* Usage Progress */}
          <div className="mt-6 pt-6 border-t border-white/20">
            <div className="flex items-center justify-between text-sm mb-2">
              <span className="opacity-90">Использовано кодов</span>
              <span className="font-bold">{referralData.timesUsed} / {referralData.maxUses}</span>
            </div>
            <div className="w-full h-2 bg-white/20 rounded-full overflow-hidden">
              <motion.div
                initial={{ width: 0 }}
                animate={{ width: `${(referralData.timesUsed / referralData.maxUses) * 100}%` }}
                transition={{ duration: 1, ease: 'easeOut' }}
                className="h-full bg-white rounded-full"
              />
            </div>
          </div>
        </div>
      </motion.div>

      {/* Statistics */}
      {stats && stats.hasReferralCode && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ delay: 0.2 }}
            className="p-6 bg-white rounded-2xl shadow-md"
          >
            <div className="flex items-center gap-3 mb-2">
              <div className="p-2 bg-purple-100 rounded-lg">
                <Users className="w-5 h-5 text-purple-600" />
              </div>
              <div className="text-sm text-gray-600">Всего рефералов</div>
            </div>
            <div className="text-3xl font-bold text-gray-900">{stats.totalReferrals}</div>
            <div className="text-xs text-gray-500 mt-1">
              {stats.recentReferrals} за последний месяц
            </div>
          </motion.div>

          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ delay: 0.3 }}
            className="p-6 bg-white rounded-2xl shadow-md"
          >
            <div className="flex items-center gap-3 mb-2">
              <div className="p-2 bg-green-100 rounded-lg">
                <TrendingUp className="w-5 h-5 text-green-600" />
              </div>
              <div className="text-sm text-gray-600">Заработано баллов</div>
            </div>
            <div className="text-3xl font-bold text-gray-900">
              {stats.totalBonusEarned.toLocaleString('ru-RU', { maximumFractionDigits: 0 })}
            </div>
            <div className="text-xs text-gray-500 mt-1">
              по {stats.bonusPerReferral} за реферала
            </div>
          </motion.div>

          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            transition={{ delay: 0.4 }}
            className="p-6 bg-white rounded-2xl shadow-md"
          >
            <div className="flex items-center gap-3 mb-2">
              <div className="p-2 bg-orange-100 rounded-lg">
                <Award className="w-5 h-5 text-orange-600" />
              </div>
              <div className="text-sm text-gray-600">Достижение</div>
            </div>
            <div className="text-2xl font-bold text-gray-900">
              {stats.totalReferrals >= 10 ? '🏆 Эксперт' :
               stats.totalReferrals >= 5 ? '⭐ Активный' :
               stats.totalReferrals >= 1 ? '🌟 Новичок' : '🎯 Старт'}
            </div>
            <div className="text-xs text-gray-500 mt-1">
              {stats.totalReferrals < 10 && `До следующего: ${10 - stats.totalReferrals}`}
            </div>
          </motion.div>
        </div>
      )}

      {/* Recent Referrals */}
      {stats && stats.topReferrals && stats.topReferrals.length > 0 && (
        <motion.div
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          transition={{ delay: 0.5 }}
          className="bg-white rounded-2xl shadow-md p-6"
        >
          <h3 className="text-lg font-bold text-gray-900 mb-4 flex items-center gap-2">
            <Users className="w-5 h-5 text-purple-600" />
            Последние рефералы
          </h3>
          <div className="space-y-3">
            {stats.topReferrals.map((referral, index) => (
              <motion.div
                key={index}
                initial={{ opacity: 0, x: -20 }}
                animate={{ opacity: 1, x: 0 }}
                transition={{ delay: 0.6 + index * 0.1 }}
                className="flex items-center justify-between p-3 bg-gray-50 rounded-xl hover:bg-gray-100 transition-colors"
              >
                <div className="flex items-center gap-3">
                  <div className="w-10 h-10 bg-gradient-to-br from-purple-500 to-pink-500 rounded-full flex items-center justify-center text-white font-bold">
                    {referral.userName.charAt(0)}
                  </div>
                  <div>
                    <div className="font-medium text-gray-900">{referral.userName}</div>
                    <div className="text-xs text-gray-500">
                      Присоединился {new Date(referral.joinedAt).toLocaleDateString('ru-RU')}
                    </div>
                  </div>
                </div>
                <div className="text-right">
                  <div className="font-bold text-purple-600">+{referral.bonusAwarded}</div>
                  <div className="text-xs text-gray-500">баллов</div>
                </div>
              </motion.div>
            ))}
          </div>
        </motion.div>
      )}

      {/* How it Works */}
      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ delay: 0.7 }}
        className="bg-gradient-to-r from-blue-50 to-purple-50 rounded-2xl p-6"
      >
        <h3 className="text-lg font-bold text-gray-900 mb-4">📝 Как это работает?</h3>
        <div className="space-y-3 text-sm text-gray-700">
          <div className="flex items-start gap-3">
            <div className="flex-shrink-0 w-6 h-6 bg-purple-500 text-white rounded-full flex items-center justify-center text-xs font-bold">1</div>
            <div>Поделись своим кодом или ссылкой с друзьями</div>
          </div>
          <div className="flex items-start gap-3">
            <div className="flex-shrink-0 w-6 h-6 bg-purple-500 text-white rounded-full flex items-center justify-center text-xs font-bold">2</div>
            <div>Друг регистрируется и вводит твой код</div>
          </div>
          <div className="flex items-start gap-3">
            <div className="flex-shrink-0 w-6 h-6 bg-purple-500 text-white rounded-full flex items-center justify-center text-xs font-bold">3</div>
            <div>Вы оба получаете бонусные баллы! 🎉</div>
          </div>
        </div>
      </motion.div>
    </div>
  );
}
