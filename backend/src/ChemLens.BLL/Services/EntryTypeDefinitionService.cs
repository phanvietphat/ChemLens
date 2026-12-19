using System.Text.Json;
using ChemLens.BLL.Dtos;
using ChemLens.DAL;
using ChemLens.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChemLens.BLL.Services;

public sealed class EntryTypeDefinitionService
{
    private readonly ChemLensDbContext _context;

    public EntryTypeDefinitionService(ChemLensDbContext context) => _context = context;

    public async Task<IReadOnlyList<EntryTypeDefinition>> GetAsync(bool includeInactive, CancellationToken cancellationToken = default)
    {
        var query = _context.EntryTypeDefinitions.AsNoTracking();
        if (!includeInactive) query = query.Where(item => item.IsActive);
        return await query.OrderBy(item => item.LabelEn).ToListAsync(cancellationToken);
    }

    public async Task<EntryTypeDefinition?> GetAsync(long id, CancellationToken cancellationToken = default) =>
        await _context.EntryTypeDefinitions.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    public async Task<EntryTypeDefinition> CreateAsync(EntryTypeDefinitionRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        var item = new EntryTypeDefinition
        {
            Key = request.Key.Trim(),
            LabelVi = request.LabelVi.Trim(),
            LabelEn = request.LabelEn.Trim(),
            Icon = request.Icon?.Trim(),
            Color = request.Color?.Trim(),
            SchemaTemplateJson = NormalizeJson(request.SchemaTemplateJson),
            IsActive = request.IsActive,
            IsPublished = request.IsPublished
        };
        _context.EntryTypeDefinitions.Add(item);
        await _context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<EntryTypeDefinition?> UpdateAsync(long id, EntryTypeDefinitionRequest request, CancellationToken cancellationToken = default)
    {
        Validate(request);
        var item = await _context.EntryTypeDefinitions.FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken);
        if (item is null) return null;
        item.Key = request.Key.Trim();
        item.LabelVi = request.LabelVi.Trim();
        item.LabelEn = request.LabelEn.Trim();
        item.Icon = request.Icon?.Trim();
        item.Color = request.Color?.Trim();
        item.SchemaTemplateJson = NormalizeJson(request.SchemaTemplateJson);
        item.IsActive = request.IsActive;
        item.IsPublished = request.IsPublished;
        await _context.SaveChangesAsync(cancellationToken);
        return item;
    }

    public async Task<bool> DeleteAsync(long id, CancellationToken cancellationToken = default)
    {
        var item = await _context.EntryTypeDefinitions.FirstOrDefaultAsync(entry => entry.Id == id, cancellationToken);
        if (item is null) return false;
        _context.EntryTypeDefinitions.Remove(item);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static void Validate(EntryTypeDefinitionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Key) ||
            string.IsNullOrWhiteSpace(request.LabelVi) ||
            string.IsNullOrWhiteSpace(request.LabelEn))
            throw new ArgumentException("Key and bilingual labels are required.");
    }

    private static string? NormalizeJson(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return null;
        using var document = JsonDocument.Parse(value);
        return document.RootElement.GetRawText();
    }
}
