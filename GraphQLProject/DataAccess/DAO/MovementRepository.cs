using GraphQLProject.DataAccess.Entity;
using Microsoft.EntityFrameworkCore;

namespace GraphQLProject.DataAccess.DAO
{
    public class MovementRepository
    {
        private readonly SampleAppDbContext _context;
        public MovementRepository(SampleAppDbContext context)
        {
            _context = context;
        }

        public List<Movement> GetMovements()
        {
            return _context.Movement.ToList();
        }

        public Movement GetMovementById(int id)
        {
            var movement = _context.Movement.Include(m => m.Product).Where(m => m.MovementId == id).FirstOrDefault();
            if (movement != null) return movement;
            return null!;
        }

        public List<Movement> GetMovementsWithProduct()
        {
            return _context.Movement.Include(m => m.Product).ToList();
        }

        public List<Movement> GetMovementsByProduct(int productId)
        {
            return _context.Movement.Include(m => m.Product).Where(m => m.ProductId == productId).OrderBy(m => m.MovementDate).ToList();
        }

        public async Task<Movement> CreateMovement(Movement movement)
        {
            await _context.Movement.AddAsync(movement);
            await _context.SaveChangesAsync();
            return movement;
        }

        public async Task<Movement> DeleteMovement(int id)
        {
            var toDelete = await _context.Movement.FindAsync(id);
            if (toDelete == null) return null!;
            _context.Movement.Remove(toDelete);
            await _context.SaveChangesAsync();
            return toDelete;
        }
    }
}
