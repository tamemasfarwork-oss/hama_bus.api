namespace Application.Featrues.CrowdingLevels.Query;

// مستوى زحمة يعرضه التطبيق أمام السائق (record بدل إرجاع كيان الداتا بيس مباشرة)
// LevelId: القيمة (1 إلى 5) | Name: اسم المستوى | Description: ما يراه السائق (تعليمات التقدير)
public record CrowdingLevelDto(
    int LevelId,
    string Name,
    string Description);
