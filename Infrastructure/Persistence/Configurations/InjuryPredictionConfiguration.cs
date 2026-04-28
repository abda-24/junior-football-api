using JuniorFootball.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Persistence.Configurations;

public class InjuryPredictionConfiguration : IEntityTypeConfiguration<InjuryPrediction>
{
    public void Configure(EntityTypeBuilder<InjuryPrediction> builder)
    {
        builder.HasKey(x => x.Id);

        builder.HasData(
            new InjuryPrediction
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), // GUID ثابت
                Title = "تنبيه: إجهاد عضلات الفخذ",
                Advice = "بناءً على شدة تمرين الأمس، عضلاتك تحتاج لراحة أو تمرين خفيف اليوم لتجنب التمزق.",
                CreatedAt = new DateTime(2026, 1, 1) // تاريخ ثابت
            },
            new InjuryPrediction
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Title = "نصيحة: ثبات الكاحل",
                Advice = "لوحظ وجود ضغط عالي على الكاحل الأيسر في آخر جلسة، ننصح بارتداء داعم خفيف أثناء الجري.",
                CreatedAt = new DateTime(2026, 1, 1)
            },
            new InjuryPrediction
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Title = "تحذير: معدل الترطيب",
                Advice = "معدل فقدان السوائل لديك عالٍ، شرب الماء بانتظام سيقلل من فرص حدوث التشنجات العضلية.",
                CreatedAt = new DateTime(2026, 1, 1)
            }
        );
    }
}