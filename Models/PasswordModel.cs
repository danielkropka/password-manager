using System;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace Password_Manager.Models
{
    public class PasswordModel
    {
        [BsonId]
        public ObjectId Id { get; set; }

        public byte[] Key { get; set; }
        public byte[] IV { get; set; }
        public string UserId { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Url { get; set; }
        public string Password { get; set; }
        public string Note { get; set; }
        public string FirstLetter
        {
            get => Name?[0].ToString().ToUpper();
        }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
