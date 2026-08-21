namespace _3DEducation.Domain.Enums;

/// <summary>Тип объекта, на который ссылается LessonStep.ObjectId (раздел 45 ТЗ требует ObjectId; ObjectType добавлен, чтобы знать, в какой таблице искать).</summary>
public enum GeoObjectType
{
    Country,
    City,
    Mountain,
    River,
    Lake,
    Ocean,
    Sea
}
