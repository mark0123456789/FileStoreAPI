using System;
using System.Collections.Generic;

namespace FileStoreAPI.Models;

public partial class File
{
    public Guid Id { get; set; }

    public byte[]? FileData { get; set; }

    public string? FileName { get; set; }

    public string? ContetntType { get; set; }

    public DateTime? Regtime { get; set; }
}
