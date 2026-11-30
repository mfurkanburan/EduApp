using System.Text.RegularExpressions;
using EduApp.Web.Models;
using EduApp.Web.Services;
using EduApp.Web.ViewModels;
using Ganss.Xss;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace EduApp.Web.Controllers;

[Authorize]
public class LessonsController : Controller
{
    private readonly CurriculumService _curriculumService;
    private readonly FileService _fileService;
    private readonly EnrollmentService _enrollmentService;

    public LessonsController(
        CurriculumService curriculumService,
        FileService fileService,
        EnrollmentService enrollmentService)
    {
        _curriculumService = curriculumService;
        _fileService = fileService;
        _enrollmentService = enrollmentService;
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpGet("bolumler/{sectionId:int}/dersler/yeni")]
    public async Task<IActionResult> Create(int sectionId, LessonType type = LessonType.Text)
    {
        CourseSection? section = await _curriculumService.GetCourseSectionByIdAsync(sectionId);

        if (section is null) return NotFound();

        if (section.Course is null) return NotFound();

        if (!User.CanManageCourse(section.Course)) return Forbid();

        if (!Enum.IsDefined(type)) type = LessonType.Text;

        CreateLessonViewModel model = new()
        {
            CourseSectionId = section.Id,
            CourseId = section.CourseId,
            CourseTitle = section.Course?.Title ?? "",
            SectionTitle = section.Title,
            Type = type
        };

        return View(model);
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpPost("bolumler/{sectionId:int}/dersler/yeni")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(
        int sectionId,
        CreateLessonViewModel model)
    {
        if (sectionId != model.CourseSectionId) return BadRequest();

        CourseSection? section = await _curriculumService
            .GetCourseSectionByIdAsync(sectionId);

        if (section is null) return NotFound();

        if (section.Course is null) return NotFound();

        if (!User.CanManageCourse(section.Course)) return Forbid();

        if (section.CourseId != model.CourseId) return BadRequest();

        if (!Enum.IsDefined(model.Type))
        {
            ModelState.AddModelError(nameof(CreateLessonViewModel.Type), "Geçerli bir içerik türü seçiniz.");
        }

        string sanitizedContent = "";
        string? videoEmbedUrl = null;

        switch (model.Type)
        {
            case LessonType.Text:
                sanitizedContent = SanitizeLessonContent(model.Content);
                break;

            case LessonType.Material:
                string? materialFileError = _fileService.ValidateMaterial(model.MaterialFile, isRequired: true);
                if (materialFileError is not null)
                {
                    ModelState.AddModelError(nameof(CreateLessonViewModel.MaterialFile), materialFileError);
                }
                break;

            case LessonType.Video:
                videoEmbedUrl = GetYouTubeEmbedUrl(model.VideoUrl);
                if (videoEmbedUrl is null)
                {
                    ModelState.AddModelError(nameof(CreateLessonViewModel.VideoUrl), "Geçerli bir YouTube video bağlantısı giriniz.");
                }
                break;
        }

        if (!ModelState.IsValid)
        {
            PrepareCreateViewModel(model, section);

            return View(model);
        }

        string? materialFilePath = model.Type == LessonType.Material && model.MaterialFile is not null
            ? await _fileService.SavePrivateFileAsync(model.MaterialFile, "materials")
            : null;

        Lesson lesson = new()
        {
            Title = model.Title.Trim(),
            Type = model.Type,
            Content = sanitizedContent,
            MaterialPath = materialFilePath,
            VideoUrl = videoEmbedUrl,
            Order = await _curriculumService.GetNextOrderAsync(sectionId),
            CourseSectionId = sectionId
        };

        await _curriculumService.CreateLessonAsync(lesson);

        return RedirectToAction("Details", "Courses", new { id = model.CourseId, lessonId = lesson.Id });
    }

    private static void PrepareCreateViewModel(CreateLessonViewModel model, CourseSection section)
    {
        model.CourseSectionId = section.Id;
        model.CourseId = section.CourseId;
        model.CourseTitle = section.Course?.Title ?? "";
        model.SectionTitle = section.Title;
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpGet("dersler/{id:int}/duzenle")]
    public async Task<IActionResult> Edit(int id)
    {
        Lesson? lesson = await _curriculumService.GetLessonByIdAsync(id);

        if (lesson is null) return NotFound();

        Course? course = lesson.CourseSection?.Course;

        if (course is null) return NotFound();

        if (!User.CanManageCourse(course)) return Forbid();

        EditLessonViewModel model = new()
        {
            Id = lesson.Id,
            CourseSectionId = lesson.CourseSectionId,
            CourseId = lesson.CourseSection?.CourseId ?? 0,
            CourseTitle = lesson.CourseSection?.Course?.Title ?? "",
            SectionTitle = lesson.CourseSection?.Title ?? "",
            Type = lesson.Type,
            Title = lesson.Title,
            Order = lesson.Order,
            Content = lesson.Content,
            ExistingMaterialPath = lesson.MaterialPath,
            VideoUrl = lesson.VideoUrl
        };

        return View(model);
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpPost("dersler/{id:int}/duzenle")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditLessonViewModel model)
    {
        Lesson? existingLesson = await _curriculumService.GetLessonByIdAsync(model.Id);

        if (existingLesson is null) return NotFound();

        Course? course = existingLesson.CourseSection?.Course;

        if (course is null) return NotFound();

        if (!User.CanManageCourse(course)) return Forbid();

        if (existingLesson.CourseSectionId != model.CourseSectionId) return BadRequest();

        if (course.Id != model.CourseId) return BadRequest();

        string sanitizedContent = "";
        string? videoEmbedUrl = null;

        switch (existingLesson.Type)
        {
            case LessonType.Text:
                sanitizedContent = SanitizeLessonContent(model.Content);
                break;

            case LessonType.Material:
                bool isFileRequired = string.IsNullOrWhiteSpace(existingLesson.MaterialPath);
                string? materialFileError = _fileService.ValidateMaterial(model.MaterialFile, isRequired: isFileRequired);
                if (materialFileError is not null)
                {
                    ModelState.AddModelError(nameof(EditLessonViewModel.MaterialFile), materialFileError);
                }
                break;

            case LessonType.Video:
                videoEmbedUrl = GetYouTubeEmbedUrl(model.VideoUrl);
                if (videoEmbedUrl is null)
                {
                    ModelState.AddModelError(nameof(EditLessonViewModel.VideoUrl), "Geçerli bir YouTube video bağlantısı giriniz.");
                }
                break;
        }

        if (!ModelState.IsValid)
        {
            PrepareEditViewModel(model, existingLesson);

            return View(model);
        }

        string? materialFilePath = existingLesson.MaterialPath;
        string? newMaterialFilePath = null;

        if (existingLesson.Type == LessonType.Material && model.MaterialFile is not null)
        {
            newMaterialFilePath = await _fileService.SavePrivateFileAsync(model.MaterialFile, "materials");
            materialFilePath = newMaterialFilePath;
        }

        Lesson updatedLesson = new()
        {
            Id = existingLesson.Id,
            CourseSectionId = existingLesson.CourseSectionId,
            Title = model.Title.Trim(),
            Order = model.Order,
            Content = sanitizedContent,
            MaterialPath = materialFilePath,
            VideoUrl = videoEmbedUrl
        };

        await _curriculumService.UpdateLessonAsync(updatedLesson);

        if (existingLesson.Type == LessonType.Material && model.MaterialFile is not null && existingLesson.MaterialPath != newMaterialFilePath)
        {
            _fileService.DeletePrivateFile(existingLesson.MaterialPath, "materials");
        }

        return RedirectToAction("Details", "Courses", new { id = model.CourseId, lessonId = existingLesson.Id });
    }

    private static void PrepareEditViewModel(EditLessonViewModel model, Lesson existingLesson)
    {
        model.CourseSectionId = existingLesson.CourseSectionId;
        model.CourseId = existingLesson.CourseSection?.CourseId ?? 0;
        model.CourseTitle = existingLesson.CourseSection?.Course?.Title ?? "";
        model.SectionTitle = existingLesson.CourseSection?.Title ?? "";
        model.Type = existingLesson.Type;
        model.ExistingMaterialPath = existingLesson.MaterialPath;
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpGet("dersler/{id:int}/sil")]
    public async Task<IActionResult> Delete(int id)
    {
        Lesson? lesson = await _curriculumService.GetLessonByIdAsync(id);

        if (lesson is null) return NotFound();

        Course? course = lesson.CourseSection?.Course;

        if (course is null) return NotFound();

        if (!User.CanManageCourse(course)) return Forbid();

        DeleteLessonViewModel model = new()
        {
            Id = lesson.Id,
            CourseSectionId = lesson.CourseSectionId,
            CourseId = lesson.CourseSection?.CourseId ?? 0,
            CourseTitle = lesson.CourseSection?.Course?.Title ?? "",
            SectionTitle = lesson.CourseSection?.Title ?? "",
            Title = lesson.Title,
            MaterialPath = lesson.MaterialPath
        };

        return View(model);
    }

    [Authorize(Roles = ApplicationRoles.InstructorOrAdmin)]
    [HttpPost("dersler/{id:int}/sil")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(DeleteLessonViewModel model)
    {
        Lesson? lesson = await _curriculumService.GetLessonByIdAsync(model.Id);

        if (lesson is null) return NotFound();

        Course? course = lesson.CourseSection?.Course;

        if (course is null) return NotFound();

        if (!User.CanManageCourse(course)) return Forbid();

        if (lesson.CourseSectionId != model.CourseSectionId) return BadRequest();

        if (course.Id != model.CourseId) return BadRequest();

        string? materialPath = lesson.MaterialPath;

        bool deleted = await _curriculumService.DeleteLessonAsync(lesson.Id);

        if (!deleted) return NotFound();

        _fileService.DeletePrivateFile(materialPath, "materials");

        return RedirectToAction("Details", "Courses", new { id = course.Id });
    }

    private string SanitizeLessonContent(string? content)
    {
        string sanitized = new HtmlSanitizer().Sanitize(content ?? "").Trim();
        string plainText = Regex.Replace(sanitized, "<[^>]*>", "").Replace("&nbsp;", "").Trim();

        if (string.IsNullOrWhiteSpace(plainText))
        {
            ModelState.AddModelError("Content", "Ders içeriği boş bırakılamaz.");
        }

        return sanitized;
    }

    private static string? GetYouTubeEmbedUrl(string? url)
    {
        if (string.IsNullOrWhiteSpace(url)) return null;

        Match match = Regex.Match(
            url.Trim(),
            @"(?:youtube\.com/(?:watch\?(?:.*&)?v=|embed/|shorts/)|youtu\.be/)([a-zA-Z0-9_-]{11})",
            RegexOptions.IgnoreCase);

        return match.Success
            ? $"https://www.youtube.com/embed/{match.Groups[1].Value}"
            : null;
    }

    [HttpGet("dersler/{id:int}/materyal")]
    public async Task<IActionResult> Material(int id)
    {
        Lesson? lesson = await _curriculumService.GetLessonByIdAsync(id);

        if (lesson is null || lesson.CourseSection?.Course is null || string.IsNullOrWhiteSpace(lesson.MaterialPath))
        {
            return NotFound();
        }

        Course course = lesson.CourseSection.Course;

        if (!User.CanManageCourse(course))
        {
            string? currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            bool isEnrolled = User.IsInRole(ApplicationRoles.Student)
                && !string.IsNullOrWhiteSpace(currentUserId)
                && await _enrollmentService.IsEnrolledAsync(currentUserId, course.Id);

            if (!isEnrolled) return Forbid();
        }

        string? physicalPath = _fileService.GetPrivateFilePath(lesson.MaterialPath, "materials");

        if (physicalPath is null) return NotFound();

        string contentType = _fileService.GetContentType(physicalPath);
        string extension = Path.GetExtension(physicalPath).ToLowerInvariant();

        Response.Headers.CacheControl = "private, no-store";

        if (extension == ".pdf")
        {
            return PhysicalFile(physicalPath, contentType);
        }

        return PhysicalFile(physicalPath, contentType, Path.GetFileName(physicalPath));
    }
}