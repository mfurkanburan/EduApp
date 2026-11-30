namespace EduApp.Web.Models;

public class Lesson
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public LessonType Type { get; set; } = LessonType.Text;
    public string Content { get; set; } = "";
    public string? MaterialPath { get; set; }
    public string? VideoUrl { get; set; }
    public int Order { get; set; }
    public int CourseSectionId { get; set; }
    public CourseSection? CourseSection { get; set; }
    public List<LessonProgress> Progress { get; set; } = new List<LessonProgress>();
}