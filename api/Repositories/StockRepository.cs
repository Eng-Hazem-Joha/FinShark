using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Data;
using api.DTOs.Stock;
using api.Helpers;
using api.Interfaces;
using api.Models;
using Microsoft.EntityFrameworkCore;

namespace api.Repositories
{
    public class StockRepository : IStockRepository
    {

        private readonly AppDbContext _appDbContext;
        public StockRepository(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        public async Task<Stock> CreateStockAsync(Stock stockModel)
        {
            await _appDbContext.Stocks.AddAsync(stockModel);
            await _appDbContext.SaveChangesAsync();
            return stockModel;
        }

        public async Task<Stock?> DeleteStockAsync(int id)
        {
            var stockModel = await _appDbContext.Stocks.FirstOrDefaultAsync(c => c.Id == id);
            if (stockModel == null) { return null; }
            _appDbContext.Stocks.Remove(stockModel);
            await _appDbContext.SaveChangesAsync();
            return stockModel;
        }

        public async Task<List<Stock>> GetAllStockAsync(QueryObject query)
        {
            var stocks = _appDbContext.Stocks.Include(c => c.Comments).AsQueryable();
            // Filtering
            if (!string.IsNullOrWhiteSpace(query.Symbol))
            {
                stocks = stocks.Where(c => c.Symbol.Contains(query.Symbol));
            }
            if (!string.IsNullOrWhiteSpace(query.CompanyName))
            {
                stocks = stocks.Where(c => c.CompanyName.Contains(query.CompanyName));
            }
            // Sorting
            if (!string.IsNullOrWhiteSpace(query.SortBy))
            {
                if (query.SortBy.Equals("Symbol", StringComparison.OrdinalIgnoreCase))
                {
                    stocks = query.IsDecinding ? stocks.OrderByDescending(c => c.Symbol) : stocks.OrderBy(c => c.Symbol);
                }
                else if (query.SortBy.Equals("CompanyName", StringComparison.OrdinalIgnoreCase))
                {
                    stocks = query.IsDecinding ? stocks.OrderByDescending(c => c.CompanyName) : stocks.OrderBy(c => c.CompanyName);
                }
            }
            // Pagination
            var skipNumber = (query.PageNumber - 1) * query.PageSize;
            stocks = stocks.Skip(skipNumber).Take(query.PageSize);

            return await stocks.ToListAsync();
        }

        public async Task<Stock?> GetStockByIdAsync(int id)
        {
            return await _appDbContext.Stocks.Include(c => c.Comments).FirstOrDefaultAsync(x => x.Id == id);
        }

        public Task<bool> StockExist(int id)
        {
            return _appDbContext.Stocks.AnyAsync(c => c.Id == id);
        }

        public async Task<Stock?> UpdateStockAsync(int id, UpdateStockRequestDto updateStockRequestDto)
        {
            var stockoModel = await _appDbContext.Stocks.FirstOrDefaultAsync(c => c.Id == id);
            if (stockoModel == null) { return null; }

            stockoModel.CompanyName = updateStockRequestDto.CompanyName;
            stockoModel.Symbol = updateStockRequestDto.Symbol;
            stockoModel.Purchase = updateStockRequestDto.Purchase;
            stockoModel.LastDiv = updateStockRequestDto.LastDiv;
            stockoModel.Industry = updateStockRequestDto.Industry;
            stockoModel.MarcetCap = updateStockRequestDto.MarcetCap;

            await _appDbContext.SaveChangesAsync();
            return stockoModel;
        }
    }
}