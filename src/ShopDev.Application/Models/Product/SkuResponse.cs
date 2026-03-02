namespace ShopDev.Application.Models;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.Json.Serialization;

public class SkuResponse
{
    [JsonPropertyName("id")]
    public long Id
    {
        get; set;
    }

    [JsonPropertyName("sku_no")]
    public string SkuNo { get; set; } = string.Empty;

    [JsonPropertyName("sku_name")]
    public string SkuName { get; set; } = string.Empty;

    [JsonPropertyName("sku_description")]
    [DefaultValue(null)]
    public string? SkuDescription
    {
        get; set;
    }

    [JsonPropertyName("sku_type")]
    [DefaultValue(null)]
    public byte? SkuType
    {
        get; set;
    }

    [JsonPropertyName("status")]
    public byte Status
    {
        get; set;
    }

    [JsonPropertyName("uom")]
    [DefaultValue(null)]
    public string? Uom
    {
        get; set;
    }

    [JsonPropertyName("sort")]
    public int Sort
    {
        get; set;
    }

    [JsonPropertyName("sku_price")]
    public decimal SkuPrice
    {
        get; set;
    }

    [JsonPropertyName("created_at")]
    [DefaultValue(null)]
    public DateTime? CreatedAt
    {
        get; set;
    } = null;

    [JsonPropertyName("updated_at")]
    [DefaultValue(null)]
    public DateTime? UpdatedAt
    {
        get; set;
    } = null;

    [JsonPropertyName("sku_spec")]
    public List<SkuSpecResponse> SkuSpecs
    {
        get; set;
    } = new();

    [JsonPropertyName("sku_attr")]
    [DefaultValue(null)]
    public SkuAttrResponse? SkuAttr
    {
        get; set;
    } = null;

    [JsonPropertyName("medias")]
    public List<SkuMediaResponse> SkuMedias { get; set; } = new();

    [JsonPropertyName("sku_inventories")]
    public List<SkuInventoryResponse> SkuInventories { get; set; } = new();

    [JsonPropertyName("inventory")]
    public InventoryResponse? Inventory { get; set; } = null;
}
