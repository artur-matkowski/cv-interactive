using CvInteractive.Core.Entities;

namespace CvInteractive.Core.Interfaces;

public interface IDocumentRepository
{
    Task<IEnumerable<ProjectDocument>> GetProjectDocumentsAsync(int projectId);
    Task<IEnumerable<DemoDocument>> GetDemoDocumentsAsync(int projectId);
    Task<IEnumerable<ProjectDocument>> SearchProjectDocumentsAsync(int projectId, string query);
    Task<IEnumerable<DemoDocument>> SearchDemoDocumentsAsync(int projectId, string query);
    Task<ProjectDocument> CreateProjectDocumentAsync(ProjectDocument document);
    Task<DemoDocument> CreateDemoDocumentAsync(DemoDocument document);
    Task DeleteProjectDocumentAsync(int id);
    Task DeleteDemoDocumentAsync(int id);
}
