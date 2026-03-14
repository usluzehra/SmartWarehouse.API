import { useState, useEffect } from 'react'
import {
  Box,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TablePagination,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
} from '@mui/material'
import { get } from '../api'
import type { StockBalance, PaginatedResult, Warehouse } from '../types'

interface Props {
  companyId: string
  onRefresh: () => void
}

export function StockBalancesTab({ companyId }: Props) {
  const [data, setData] = useState<PaginatedResult<StockBalance> | null>(null)
  const [warehouses, setWarehouses] = useState<Warehouse[]>([])
  const [page, setPage] = useState(1)
  const [pageSize] = useState(25)
  const [search, setSearch] = useState('')
  const [warehouseId, setWarehouseId] = useState<number | ''>('')
  const [loading, setLoading] = useState(false)

  const load = () => {
    if (!companyId) return
    setLoading(true)
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })
    if (search) params.set('search', search)
    if (warehouseId !== '') params.set('warehouseId', String(warehouseId))
    get<PaginatedResult<StockBalance>>(`/StockBalances/by-company/${companyId}?${params}`)
      .then(setData)
      .catch(() => setData(null))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    load()
  }, [companyId, page, search, warehouseId, pageSize])

  useEffect(() => {
    if (!companyId) return
    get<Warehouse[]>(`/Warehouses/by-company/${companyId}`).then(setWarehouses).catch(() => setWarehouses([]))
  }, [companyId])

  return (
    <Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 2, flexWrap: 'wrap' }}>
        <TextField label="Ara" size="small" value={search} onChange={(e) => setSearch(e.target.value)} sx={{ minWidth: 200 }} />
        <FormControl size="small" sx={{ minWidth: 180 }}>
          <InputLabel>Depo</InputLabel>
          <Select
            value={warehouseId}
            label="Depo"
            onChange={(e) => setWarehouseId(e.target.value === '' ? '' : Number(e.target.value))}
          >
            <MenuItem value="">Tümü</MenuItem>
            {warehouses.map((w) => (
              <MenuItem key={w.id} value={w.id}>{w.name}</MenuItem>
            ))}
          </Select>
        </FormControl>
      </Box>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: 'primary.main' }}>
              <TableCell sx={{ color: 'white' }}>Ürün</TableCell>
              <TableCell sx={{ color: 'white' }}>Raf</TableCell>
              <TableCell sx={{ color: 'white' }}>Bölge</TableCell>
              <TableCell sx={{ color: 'white' }} align="right">Miktar</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {loading ? (
              <TableRow><TableCell colSpan={4}>Yükleniyor...</TableCell></TableRow>
            ) : (
              (data?.data ?? []).map((row) => (
                <TableRow key={row.id}>
                  <TableCell>{row.productName} ({row.productCode})</TableCell>
                  <TableCell>{row.shelfCode}</TableCell>
                  <TableCell>{row.zoneName}</TableCell>
                  <TableCell align="right" sx={{ fontWeight: 600 }}>{row.quantity}</TableCell>
                </TableRow>
              ))
            )}
          </TableBody>
        </Table>
      </TableContainer>
      {data && (
        <TablePagination
          component="div"
          count={data.totalCount}
          page={page - 1}
          onPageChange={(_, p) => setPage(p + 1)}
          rowsPerPage={pageSize}
          rowsPerPageOptions={[25]}
        />
      )}
    </Box>
  )
}
