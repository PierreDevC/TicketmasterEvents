using Microsoft.Maui.Animations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TicketmasterEvents.Models;
using TicketmasterEvents.Models.ApiResponses;

namespace TicketmasterEvents.Services;
public class TicketmasterService : ITicketmasterService
{
    private readonly HttpClient _httpClient; // client HTTP pour faire les requêtes à l'API Ticketmaster
    private readonly Dictionary<string, CacheEntry> _cache = new(); // cache en mémoire pour les résultats de recherche
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5); // 5 minutes de cache pour les résultats de recherche

    public TicketmasterService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // méthode pour obtenir les événements en fonction des critères de recherche
    public async Task<List<Event>> GetEventsAsync(string segmentName = null, string keyword = null, string city = null, int page = 0, int size = 20)
    {
        if (string.IsNullOrWhiteSpace(Constants.ApiKey) || Constants.ApiKey == "API_KEY" )
        {
            throw new InvalidOperationException("Clé API pas trouvée, ajoutez la dans Constants.cs");
        }

        var cacheKey = BuildCacheKey(segmentName, keyword, city, page, size);

        if (_cache.TryGetValue(cacheKey, out var cached) && cached.ExpiresAt > DateTime.UtcNow) 
        {
            return cached.Events; // retourner les résultats du cache si disponibles et valides
        }

        // construit l'URL de la requête en fonction des paramètres fournis
        var url = $"{Constants.BaseUrl}events.json?apikey={Constants.ApiKey}&size={size}&page={page}";
        if (!string.IsNullOrWhiteSpace(segmentName) && segmentName != "All")
        {
            url += $"&segmentName={Uri.EscapeDataString(segmentName)}";
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            url += $"&keyword={Uri.EscapeDataString(keyword)}";
        }

        if (!string.IsNullOrWhiteSpace(city))
        {
            url += $"&city={Uri.EscapeDataString(city)}";
        }

        // fait la requête HTTP et traiter la réponse
        try
        {
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<EventSearchResponse>(json);

            var events = result?.Embedded?.Events == null
                ? new List<Event>()
                : result.Embedded.Events.Select(MapToDomain).ToList();

            // stocker les résultats dans le cache avec une date d'expiration
            _cache[cacheKey] = new CacheEntry(events, DateTime.UtcNow.Add(CacheTtl)); 

            return events;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur API: {ex.Message}");
            return new List<Event>();
        }
    }

    public void ClearCache()
    {
        _cache.Clear();
    }

    // méthode pour construire une clé de cache unique en fonction des critères de recherche
    private static string BuildCacheKey(string segmentName, string keyword, string city, int page, int size)
    {
        return $"{segmentName ?? ""}|{keyword ?? ""}|{city ?? ""}|{page}|{size}";
    }


    // classe interne pour stocker les résultats de recherche dans le cache avec une date d'expiration
    private sealed class CacheEntry
    {
        public List<Event> Events { get; }
        public DateTime ExpiresAt { get; }

        public CacheEntry(List<Event> events, DateTime expiresAt)
        {
            Events = events;
            ExpiresAt = expiresAt;
        }
    }

    private Event MapToDomain(EventDto dto)
    {
        // prendre la classification principale (ou la première si aucune n'est marquée comme primaire),
        // la meilleure image (16:9 et au moins 500px de large), la range de prix et les infoss sur le lieu
        var primaryClassification = dto.Classifications?.FirstOrDefault(c => c.Primary) ?? dto.Classifications?.FirstOrDefault();
        var bestImage = dto.Images?.OrderByDescending(i => i.Ratio == "16_9" && i.Width >= 500 && !i.Fallback).FirstOrDefault();
        var price = dto.PriceRanges?.FirstOrDefault();
        var venue = dto.Embedded?.Venues?.FirstOrDefault();

        // construire et retourner l'objet Event en utilisant les données extraites du DTO
        return new Event
        {
            Id = dto.Id,
            Name = dto.Name,
            Url = dto.Url,
            ImageUrl = bestImage?.Url,
            LocalDate = dto.Dates?.Start?.LocalDate ?? "TBD",
            LocalTime = dto.Dates?.Start?.LocalTime ?? "TBD",
            VenueName = venue?.Name ?? "Venue inconnue",
            City = venue?.City?.Name ?? "Ville inconnue",
            Genre = primaryClassification?.Genre?.Name,
            Segment = primaryClassification?.Segment?.Name,
            PriceRange = price != null ? $"${price.Min} - ${price.Max}" : "Prix non disponible"
        };
    }
}