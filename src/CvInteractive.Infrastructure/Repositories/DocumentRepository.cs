using CvInteractive.Core.Entities;
using CvInteractive.Core.Interfaces;
using CvInteractive.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CvInteractive.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly AppDbContext _context;

    public DocumentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectDocument>> GetProjectDocumentsAsync(int projectId)
    {
        return await _context.ProjectDocuments
            .Where(d => d.ProjectId == projectId)
            .OrderBy(d => d.Filename)
            .ToListAsync();
    }

    public async Task<IEnumerable<DemoDocument>> GetDemoDocumentsAsync(int projectId)
    {
        return await _context.DemoDocuments
            .Where(d => d.ProjectId == projectId)
            .OrderBy(d => d.Filename)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectDocument>> SearchProjectDocumentsAsync(int projectId, string query)
    {
        var lowerQuery = query.ToLower();
        return await _context.ProjectDocuments
            .Where(d => d.ProjectId == projectId &&
                       (d.Content.ToLower().Contains(lowerQuery) ||
                        d.Filename.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }

    public async Task<IEnumerable<DemoDocument>> SearchDemoDocumentsAsync(int projectId, string query)
    {
        var lowerQuery = query.ToLower();
        return await _context.DemoDocuments
            .Where(d => d.ProjectId == projectId &&
                       (d.Content.ToLower().Contains(lowerQuery) ||
                        d.Filename.ToLower().Contains(lowerQuery)))
            .ToListAsync();
    }

    public async Task<ProjectDocument> CreateProjectDocumentAsync(ProjectDocument document)
    {
        document.CreatedAt = DateTime.UtcNow;
        _context.ProjectDocuments.Add(document);
        await _context.SaveChangesAsync();
        return document;
    }

    public async Task<DemoDocument> CreateDemoDocumentAsync(DemoDocument document)
    {
        document.CreatedAt = DateTime.UtcNow;
        _context.DemoDocuments.Add(document);
        await _context.SaveChangesAsync();
        return document;
    }

    public async Task DeleteProjectDocumentAsync(int id)
    {
        var doc = await _context.ProjectDocuments.FindAsync(id);
        if (doc != null)
        {
            _context.ProjectDocuments.Remove(doc);
            await _context.SaveChangesAsync();
        }
    }

    public async Task DeleteDemoDocumentAsync(int id)
    {
        var doc = await _context.DemoDocuments.FindAsync(id);
        if (doc != null)
        {
            _context.DemoDocuments.Remove(doc);
            await _context.SaveChangesAsync();
        }
    }
}
