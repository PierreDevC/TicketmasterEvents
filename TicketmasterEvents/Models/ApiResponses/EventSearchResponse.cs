using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace TicketmasterEvents.Models.ApiResponses;
public class EventSearchResponse
{
    [JsonPropertyName("_embedded")]
    public EmbeddedResponse Embedded { get; set; }
}

public class EmbeddedResponse
{
    [JsonPropertyName("events")]
    public List<EventDto> Events { get; set; }
}

public class EventDto
{
    [JsonPropertyName("id")] public string Id { get; set; }
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("url")] public string Url { get; set; }
    [JsonPropertyName("images")] public List<ImageDto> Images { get; set; }
    [JsonPropertyName("dates")] public DatesDto Dates { get; set; }
    [JsonPropertyName("classifications")] public List<ClassificationDto> Classifications { get; set; }
    [JsonPropertyName("priceRanges")] public List<PriceRangeDto> PriceRanges { get; set; }
    [JsonPropertyName("_embedded")] public EmbeddedVenues Embedded { get; set; }
}

public class ImageDto
{
    [JsonPropertyName("url")] public string Url { get; set; }
    [JsonPropertyName("ratio")] public string Ratio { get; set; }
    [JsonPropertyName("width")] public int Width { get; set; }
    [JsonPropertyName("height")] public int Height { get; set; }
    [JsonPropertyName("fallback")] public bool Fallback { get; set; }
}

public class DatesDto
{
    [JsonPropertyName("start")] public StartDateDto Start { get; set; }
}

public class StartDateDto
{
    [JsonPropertyName("localDate")] public string LocalDate { get; set; }
    [JsonPropertyName("localTime")] public string LocalTime { get; set; }
}

public class ClassificationDto
{
    [JsonPropertyName("primary")] public bool Primary { get; set; }
    [JsonPropertyName("segment")] public SegmentDto Segment { get; set; }
    [JsonPropertyName("genre")] public GenreDto Genre { get; set; }
}

public class SegmentDto { 
    [JsonPropertyName("name")] public string Name { get; set; } 
}
public class GenreDto {
    [JsonPropertyName("name")] public string Name { get; set; } 
}

public class PriceRangeDto
{
    [JsonPropertyName("currency")] public string Currency { get; set; }
    [JsonPropertyName("min")] public double Min { get; set; }
    [JsonPropertyName("max")] public double Max { get; set; }
}

public class EmbeddedVenues
{
    [JsonPropertyName("venues")] public List<VenueDto> Venues { get; set; }
}

public class VenueDto
{
    [JsonPropertyName("name")] public string Name { get; set; }
    [JsonPropertyName("city")] public CityDto City { get; set; }
}

public class CityDto { [JsonPropertyName("name")] public string Name { get; set; } }