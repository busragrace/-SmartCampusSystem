using System;
using System.Collections.Generic;
using SmartCampus.Domain.Interfaces;
using SmartCampus.Domain.Models;

namespace SmartCampus.Domain.Entities
{
    public abstract class User : IObserver
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public List<string> PreferredChannels { get; set; } = new List<string>();
        public abstract string Role { get; }

        protected User(string name, string email, string phoneNumber, List<string> preferredChannels)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            PreferredChannels = preferredChannels ?? new List<string>();
        }

        public abstract void Update(Announcement announcement);
    }
}
