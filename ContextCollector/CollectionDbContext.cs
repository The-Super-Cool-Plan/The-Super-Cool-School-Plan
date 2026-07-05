using ContextCollector.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Reflection;

namespace ContextCollector
{
    public class CollectionDbContext : DbContext
    {
        public CollectionDbContext(DbContextOptions<CollectionDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Load all assemblies in the current AppDomain
            var assemblies = AppDomain.CurrentDomain.GetAssemblies()
                .Where(a => !a.IsDynamic)
                .ToArray();

            // Apply configurations from all assemblies
            foreach (var assembly in assemblies)
            {
                modelBuilder.ApplyConfigurationsFromAssembly(assembly);
            }

            // Automatically register all DbSet properties in the context
            foreach (var assembly in assemblies)
            {
                var dbSetTypes = assembly.GetTypes()
                    .Where(t => typeof(IEntity).IsAssignableFrom(t) &&
                    t.IsClass && !t.IsAbstract);
                foreach (var entityType in dbSetTypes)
                {
                    modelBuilder.Entity(entityType);
                }
            }

            base.OnModelCreating(modelBuilder);
        }
    }
}
