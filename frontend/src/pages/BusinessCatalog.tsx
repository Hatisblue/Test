import { useEffect, useState } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { Link } from 'react-router-dom';
import {
  Search,
  MapPin,
  Star,
  Filter,
  Store,
  Coffee,
  ShoppingBag,
  Globe,
  Sparkles,
  ArrowLeft
} from 'lucide-react';
import { businessService, type Business } from '../services/api';
import { BusinessType } from '../types';
import { toast } from 'sonner';

const BusinessCatalog = () => {
  const [businesses, setBusinesses] = useState<Business[]>([]);
  const [loading, setLoading] = useState(true);
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedType, setSelectedType] = useState<BusinessType | 'all'>('all');

  useEffect(() => {
    loadBusinesses();
  }, []);

  const loadBusinesses = async () => {
    try {
      const data = await businessService.getAll();
      setBusinesses(data);
    } catch (error) {
      toast.error('Ошибка загрузки бизнесов');
    } finally {
      setLoading(false);
    }
  };

  const filteredBusinesses = businesses.filter(b => {
    const matchesSearch = b.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
      b.city.toLowerCase().includes(searchQuery.toLowerCase());

    const matchesType = selectedType === 'all' || b.type === selectedType;

    return matchesSearch && matchesType;
  });

  const getTypeIcon = (type: BusinessType) => {
    switch(type) {
      case BusinessType.Restaurant: return <Store className="w-5 h-5" />;
      case BusinessType.Cafe: return <Coffee className="w-5 h-5" />;
      case BusinessType.RetailStore: return <ShoppingBag className="w-5 h-5" />;
      case BusinessType.OnlineStore: return <Globe className="w-5 h-5" />;
      default: return <Store className="w-5 h-5" />;
    }
  };

  const getTypeLabel = (type: BusinessType) => {
    const labels = ['Ресторан', 'Кафе', 'Магазин', 'Интернет-магазин', 'Услуги', 'Другое'];
    return labels[type];
  };

  const types = [
    { value: 'all', label: 'Все', icon: <Filter className="w-4 h-4" /> },
    { value: BusinessType.Restaurant, label: 'Рестораны', icon: <Store className="w-4 h-4" /> },
    { value: BusinessType.Cafe, label: 'Кафе', icon: <Coffee className="w-4 h-4" /> },
    { value: BusinessType.RetailStore, label: 'Магазины', icon: <ShoppingBag className="w-4 h-4" /> },
    { value: BusinessType.OnlineStore, label: 'Онлайн', icon: <Globe className="w-4 h-4" /> },
  ];

  if (loading) {
    return (
      <div className="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100">
        <div className="max-w-7xl mx-auto px-4 py-12">
          <div className="text-center">
            <div className="animate-spin rounded-full h-12 w-12 border-b-2 border-primary-600 mx-auto"></div>
          </div>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gradient-to-br from-slate-50 via-white to-slate-100">
      {/* Header */}
      <div className="glass border-b border-white/20 sticky top-0 z-50">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center h-20">
            <div className="flex items-center space-x-4">
              <Link to="/dashboard">
                <motion.button
                  whileHover={{ x: -5 }}
                  className="flex items-center space-x-2 text-slate-600 hover:text-primary-600"
                >
                  <ArrowLeft className="w-5 h-5" />
                </motion.button>
              </Link>
              <Sparkles className="w-8 h-8 text-primary-600" />
              <span className="text-2xl font-bold gradient-text">Каталог бизнесов</span>
            </div>
          </div>
        </div>
      </div>

      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8 py-12">
        {/* Search and Filters */}
        <div className="mb-8 space-y-4">
          <div className="relative">
            <Search className="absolute left-4 top-1/2 -translate-y-1/2 w-6 h-6 text-slate-400" />
            <input
              type="text"
              placeholder="Поиск по названию или городу..."
              value={searchQuery}
              onChange={(e) => setSearchQuery(e.target.value)}
              className="input pl-14 text-lg h-14 w-full shadow-lg"
            />
          </div>

          <div className="flex gap-2 overflow-x-auto pb-2">
            {types.map((type) => (
              <motion.button
                key={type.value}
                whileHover={{ scale: 1.05 }}
                whileTap={{ scale: 0.95 }}
                onClick={() => setSelectedType(type.value as any)}
                className={`px-4 py-2 rounded-xl font-semibold whitespace-nowrap transition-all flex items-center space-x-2 ${
                  selectedType === type.value
                    ? 'bg-primary-600 text-white shadow-lg'
                    : 'bg-white text-slate-700 hover:bg-slate-50'
                }`}
              >
                {type.icon}
                <span>{type.label}</span>
              </motion.button>
            ))}
          </div>
        </div>

        {/* Results */}
        {filteredBusinesses.length === 0 ? (
          <div className="card text-center py-12">
            <Store className="w-16 h-16 text-slate-300 mx-auto mb-4" />
            <h3 className="text-xl font-semibold mb-2">Бизнесы не найдены</h3>
            <p className="text-slate-600">Попробуйте изменить параметры поиска</p>
          </div>
        ) : (
          <>
            <div className="mb-4 text-slate-600">
              Найдено: <span className="font-semibold text-slate-900">{filteredBusinesses.length}</span> бизнесов
            </div>

            <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
              <AnimatePresence>
                {filteredBusinesses.map((business, index) => (
                  <motion.div
                    key={business.id}
                    initial={{ opacity: 0, scale: 0.9 }}
                    animate={{ opacity: 1, scale: 1 }}
                    exit={{ opacity: 0, scale: 0.9 }}
                    transition={{ delay: index * 0.05 }}
                    whileHover={{ scale: 1.02, y: -5 }}
                    className="card cursor-pointer overflow-hidden"
                  >
                    {business.coverImageUrl && (
                      <img
                        src={business.coverImageUrl}
                        alt={business.name}
                        className="w-full h-48 object-cover rounded-xl mb-4"
                      />
                    )}

                    <div className="flex items-start gap-3 mb-3">
                      {business.logoUrl ? (
                        <img
                          src={business.logoUrl}
                          alt={business.name}
                          className="w-16 h-16 rounded-xl object-cover"
                        />
                      ) : (
                        <div className="w-16 h-16 rounded-xl bg-gradient-to-br from-primary-500 to-accent-500 flex items-center justify-center">
                          {getTypeIcon(business.type)}
                        </div>
                      )}

                      <div className="flex-1">
                        <h3 className="text-xl font-bold mb-1">{business.name}</h3>
                        <div className="flex items-center gap-2 text-sm">
                          <span className="px-2 py-1 bg-slate-100 text-slate-700 rounded-lg">
                            {getTypeLabel(business.type)}
                          </span>
                          {business.isVerified && (
                            <span className="px-2 py-1 bg-green-100 text-green-700 rounded-lg flex items-center gap-1">
                              <Star className="w-3 h-3 fill-current" />
                              Проверен
                            </span>
                          )}
                        </div>
                      </div>
                    </div>

                    <p className="text-slate-600 mb-4 line-clamp-2">{business.description}</p>

                    <div className="flex items-center text-sm text-slate-500 mb-4">
                      <MapPin className="w-4 h-4 mr-1" />
                      {business.city}, {business.address}
                    </div>

                    <motion.button
                      whileHover={{ scale: 1.05 }}
                      whileTap={{ scale: 0.95 }}
                      className="btn-primary w-full"
                    >
                      Получить карту
                    </motion.button>
                  </motion.div>
                ))}
              </AnimatePresence>
            </div>
          </>
        )}
      </div>
    </div>
  );
};

export default BusinessCatalog;
