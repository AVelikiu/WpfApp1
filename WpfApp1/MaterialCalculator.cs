using System;
using System.Linq;
using WpfApp1.model;

namespace WpfApp1
{
    /// <summary>
    /// Класс для расчёта количества материала
    /// </summary>
    public static class MaterialCalculator
    {
        /// <summary>
        /// Рассчитывает количество материала для производства продукции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="productCount">Количество единиц продукции (целое, > 0)</param>
        /// <param name="param1">Параметр 1 продукции (вещественный, > 0)</param>
        /// <param name="param2">Параметр 2 продукции (вещественный, > 0)</param>
        /// <returns>
        /// Целое количество необходимого материала с учётом брака,
        /// либо -1, если параметры некорректны или типы не найдены.
        /// </returns>
        public static int CalculateMaterialAmount(
            int productTypeId,
            int materialTypeId,
            int productCount,
            double param1,
            double param2)
        {
            // Проверка входных параметров
            if (productCount <= 0 || param1 <= 0 || param2 <= 0)
            {
                return -1;
            }

            try
            {
                using (var db = new proEntities())
                {
                    var productType = db.ProductType.FirstOrDefault(pt => pt.id == productTypeId);
                    var materialType = db.MaterialType.FirstOrDefault(mt => mt.id == materialTypeId);

                    // Если типы не найдены — вернуть -1
                    if (productType == null || materialType == null)
                    {
                        return -1;
                    }

                    double coef = (double)productType.coef;                // коэффициент типа продукции
                    double defectPercent = (double)materialType.defect_percent; // процент брака

                    // Базовое количество материала на 1 единицу продукции
                    double materialPerProduct = param1 * param2 * coef;

                    // Общее количество без учета брака
                    double totalMaterial = materialPerProduct * productCount;

                    // Учитываем процент брака: увеличиваем объем
                    double totalWithDefect = totalMaterial * (1.0 + defectPercent);

                    // Защита от NaN / Infinity
                    if (double.IsNaN(totalWithDefect) || double.IsInfinity(totalWithDefect) || totalWithDefect <= 0)
                    {
                        return -1;
                    }

                    // Округляем вверх, т.к. материал — целое количество
                    return (int)Math.Ceiling(totalWithDefect);
                }
            }
            catch
            {
                // При любой ошибке — -1
                return -1;
            }
        }
    }
}
