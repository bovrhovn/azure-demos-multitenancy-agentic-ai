namespace MTOA.Agents.Helpers;


using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

public sealed class VectorRecord<TPayload>
{
    public required string Id { get; init; }
    public required string ScopeKey { get; init; }   // e.g. tenant ID
    public required float[] Vector { get; init; }    // embedding
    public string? Text { get; init; }               // optional original text
    public required TPayload Payload { get; init; }  // e.g. preference or answer
    public DateTimeOffset CreatedAt { get; init; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? ExpiresAt { get; init; }  // optional TTL
}

public sealed class InMemoryVectorStore<TPayload>
{
    // ScopeKey -> (Id -> record)
    private readonly ConcurrentDictionary<string, ConcurrentDictionary<string, VectorRecord<TPayload>>> _scopes
        = new();

    public void Upsert(VectorRecord<TPayload> record)
    {
        var scope = _scopes.GetOrAdd(record.ScopeKey, _ => new ConcurrentDictionary<string, VectorRecord<TPayload>>());
        scope[record.Id] = record;
    }

    public IReadOnlyList<(VectorRecord<TPayload> Record, float Score)> Search(
        string scopeKey,
        float[] queryVector,
        int topK = 5,
        float minScore = 0.0f)
    {
        if (!_scopes.TryGetValue(scopeKey, out var scope))
            return Array.Empty<(VectorRecord<TPayload>, float)>();

        var now = DateTimeOffset.UtcNow;

        // filter expired + compute similarity
        var scored =
            from kv in scope
            let r = kv.Value
            where r.ExpiresAt is null || r.ExpiresAt > now
            let s = CosineSimilarity(queryVector, r.Vector)
            where s >= minScore
            orderby s descending
            select (r, s);

        return scored.Take(topK).ToList();
    }

    public int RemoveExpired()
    {
        var now = DateTimeOffset.UtcNow;
        int removed = 0;

        foreach (var (scopeKey, dict) in _scopes)
        {
            foreach (var (id, rec) in dict)
            {
                if (rec.ExpiresAt is not null && rec.ExpiresAt <= now)
                {
                    if (dict.TryRemove(id, out _)) removed++;
                }
            }

            // optionally remove empty scopes
            if (dict.IsEmpty) _scopes.TryRemove(scopeKey, out _);
        }

        return removed;
    }

    private static float CosineSimilarity(float[] a, float[] b)
    {
        if (a.Length != b.Length) throw new ArgumentException("Vector lengths differ.");

        double dot = 0, normA = 0, normB = 0;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        if (normA == 0 || normB == 0) return 0;
        return (float)(dot / (Math.Sqrt(normA) * Math.Sqrt(normB)));
    }
}
