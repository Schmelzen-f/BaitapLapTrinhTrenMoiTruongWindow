using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using QLSinhVien.DAL;

namespace QLSinhVien.BLL
{
    public class StudentBLL
    {
        private readonly StudentDAL dal = new StudentDAL();

        public Task<List<Student2>> GetAllAsync()
        {
            return dal.GetAllAsync();
        }

        public Task<List<Student2>> GetDatAsync()
        {
            return dal.GetDatAsync();
        }

        private void KiemTra(Student2 sv)
        {
            if (string.IsNullOrWhiteSpace(sv.FullName))
                throw new ArgumentException("Vui lòng nhập họ tên!");

            if (double.IsNaN(sv.Score)
                || double.IsInfinity(sv.Score)
                || sv.Score < 0
                || sv.Score > 10)
                throw new ArgumentException("Điểm phải từ 0 đến 10!");

            sv.FullName = sv.FullName.Trim();
        }

        public async Task AddAsync(Student2 sv)
        {
            KiemTra(sv);

            await dal.AddAsync(sv);
        }

        public async Task<bool> UpdateAsync(Student2 sv)
        {
            KiemTra(sv);

            return await dal.UpdateAsync(sv);
        }

        public Task<bool> DeleteAsync(int id)
        {
            return dal.DeleteAsync(id);
        }
    }
}