namespace Matrix.BLL.Constants;

public static class TasksConstants
{
    public static readonly int MaxDescriptionLength = 400;
    
    public static readonly string CoefficientsJsonRequired
        = "Коефіцієнти обов'язкові!";

    public static readonly string ConstantsRequired
        = "Константні значення обов'язкові!";

    public static readonly string FailedToCreateTask
        = "Виникла помилка при створенні завдання!";

    public static readonly string FailedToUpdateTask
        = "Виникла помилка оновлення завдання!";

    public static readonly string ToLongDescription
        = $"Нотатка до завдання повинна містити менше {MaxDescriptionLength} символів";

    public static readonly string TaskNotFound
        = "Завдання не знайдене!";
}