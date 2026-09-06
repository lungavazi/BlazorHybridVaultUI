using System;
using System.Collections.Generic;

namespace VaultUI.Data.Dto
{
    public class WillResponseDto
    {
        public long Id { get; set; }
        public string? Username { get; set; }
        public string? InstitutionName { get; set; }
        public string? InstitutionAddress { get; set; }

        // Backwards-compatible single contact fields (kept)
        public string? ContactName { get; set; }
        public string? ContactRole { get; set; }
        public string? ContactPhone { get; set; }
        public string? ContactEmail { get; set; }

        public string? Notes { get; set; }

        // New: multiple contacts returned by API
        public List<WillContactDto>? Contacts { get; set; }
    }
}