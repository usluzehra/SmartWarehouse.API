import { useState, useEffect } from 'react'
import {
  Box,
  Button,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  TablePagination,
  TextField,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import { get, post } from '../api'
import type { StockMovement, PaginatedResult, Product, Shelf } from '../types'

interface Props {
  companyId: string
  onRefresh: () => void
  initialProductId?: number | null
  onClearInitialProductId?: () => void
}

export function StockMovementsTab({ companyId, onRefresh, initialProductId, onClearInitialProductId }: Props) {
  const [data, setData] = useState<PaginatedResult<StockMovement> | null>(null)
  const [page, setPage] = useState(1)
  const [pageSize] = useState(25)
  const [search, setSearch] = useState('')
  const [movementType, setMovementType] = useState<number | ''>('')
  const [loading, setLoading] = useState(false)
  const [modalOpen, setModalOpen] = useState(false)
  const [products, setProducts] = useState<Product[]>([])
  const [shelves, setShelves] = useState<Shelf[]>([])
  const [form, setForm] = useState({
    productId: 0,
    shelfId: 0,
    quantity: 1,
    movementType: 1,
    movementDate: new Date().toISOString().slice(0, 10),
    referenceNo: '',
    note: '',
  })

  const load = () => {
    if (!companyId) return
    setLoading(true)
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })
    if (search) params.set('search', search)
    if (movementType !== '') params.set('movementType', String(movementType))
    get<PaginatedResult<StockMovement>>(`/StockMovements/by-company/${companyId}?${params}`)
      .then(setData)
      .catch(() => setData(null))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    load()
  }, [companyId, page, search, movementType, pageSize])

  useEffect(() => {
    if (!companyId) return
    get<Product[]>(`/Products/by-company/${companyId}/select`).then(setProducts).catch(() => setProducts([]))
    get<Shelf[]>(`/Shelves/by-company/${companyId}`).then(setShelves).catch(() => setShelves([]))
  }, [companyId])

  useEffect(() => {
    if (initialProductId != null && products.length > 0 && shelves.length > 0) {
      setForm((f) => ({
        ...f,
        productId: products.some((p) => p.id === initialProductId) ? initialProductId : products[0].id,
        shelfId: shelves[0]?.id ?? 0,
        quantity: 1,
        movementType: 1,
      }))
      setModalOpen(true)
      onClearInitialProductId?.()
    }
  }, [initialProductId, products, shelves])

  const openAdd = () => {
    setForm({
      productId: products[0]?.id ?? 0,
      shelfId: shelves[0]?.id ?? 0,
      quantity: 1,
      movementType: 1,
      movementDate: new Date().toISOString().slice(0, 10),
      referenceNo: '',
      note: '',
    })
    setModalOpen(true)
  }

  const handleSave = async () => {
    try {
      await post('/StockMovements/create', {
        companyId,
        productId: form.productId,
        shelfId: form.shelfId,
        quantity: form.quantity,
        movementType: form.movementType,
        movementDate: form.movementDate,
        referenceNo: form.referenceNo || null,
        note: form.note || null,
      })
      setModalOpen(false)
      onRefresh()
      load()
    } catch (e: unknown) {
      alert((e as Error).message)
    }
  }

  return (
    <Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 2, flexWrap: 'wrap' }}>
        <TextField label="Ara" size="small" value={search} onChange={(e) => setSearch(e.target.value)} sx={{ minWidth: 200 }} />
        <FormControl size="small" sx={{ minWidth: 150 }}>
          <InputLabel>Hareket Tipi</InputLabel>
          <Select value={movementType} label="Hareket Tipi" onChange={(e) => setMovementType(e.target.value === '' ? '' : Number(e.target.value))}>
            <MenuItem value="">Tümü</MenuItem>
            <MenuItem value={1}>Giriş</MenuItem>
            <MenuItem value={2}>Çıkış</MenuItem>
          </Select>
        </FormControl>
        <Button variant="contained" startIcon={<AddIcon />} onClick={openAdd}>
          Stok Hareketi Ekle
        </Button>
      </Box>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: 'primary.main' }}>
              <TableCell sx={{ color: 'white' }}>Tarih</TableCell>
              <TableCell sx={{ color: 'white' }}>Ürün</TableCell>
              <TableCell sx={{ color: 'white' }}>Depo</TableCell>
              <TableCell sx={{ color: 'white' }}>Raf</TableCell>
              <TableCell sx={{ color: 'white' }}>Miktar</TableCell>
              <TableCell sx={{ color: 'white' }}>Tip</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {loading ? (
              <TableRow><TableCell colSpan={6}>Yükleniyor...</TableCell></TableRow>
            ) : (
              (data?.data ?? []).map((row) => (
                <TableRow key={row.id}>
                  <TableCell>{new Date(row.movementDate).toLocaleDateString('tr-TR')}</TableCell>
                  <TableCell>{row.productName} ({row.productCode})</TableCell>
                  <TableCell>{row.warehouseName}</TableCell>
                  <TableCell>{row.shelfCode}</TableCell>
                  <TableCell>{row.quantity}</TableCell>
                  <TableCell>
                    <Box component="span" sx={{ color: row.movementType === 1 ? 'success.main' : 'error.main', fontWeight: 600 }}>
                      {row.movementTypeText}
                    </Box>
                  </TableCell>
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

      <Dialog open={modalOpen} onClose={() => setModalOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>Stok Hareketi (Giriş / Çıkış)</DialogTitle>
        <DialogContent>
          <FormControl fullWidth margin="dense">
            <InputLabel>Hareket Tipi</InputLabel>
            <Select
              value={form.movementType}
              label="Hareket Tipi"
              onChange={(e) => setForm({ ...form, movementType: Number(e.target.value) })}
            >
              <MenuItem value={1}>Giriş</MenuItem>
              <MenuItem value={2}>Çıkış</MenuItem>
            </Select>
          </FormControl>
          <FormControl fullWidth margin="dense">
            <InputLabel>Ürün</InputLabel>
            <Select
              value={form.productId}
              label="Ürün"
              onChange={(e) => setForm({ ...form, productId: Number(e.target.value) })}
            >
              {products.map((p) => (
                <MenuItem key={p.id} value={p.id}>{p.name} ({p.productCode})</MenuItem>
              ))}
            </Select>
          </FormControl>
          <FormControl fullWidth margin="dense">
            <InputLabel>Raf</InputLabel>
            <Select
              value={form.shelfId}
              label="Raf"
              onChange={(e) => setForm({ ...form, shelfId: Number(e.target.value) })}
            >
              {shelves.map((s) => (
                <MenuItem key={s.id} value={s.id}>{s.warehouseName} - {s.code}</MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField
            fullWidth
            label="Miktar"
            type="number"
            inputProps={{ min: 1 }}
            value={form.quantity}
            onChange={(e) => setForm({ ...form, quantity: Math.max(1, parseInt(e.target.value, 10) || 0) })}
            margin="dense"
          />
          <TextField
            fullWidth
            label="Tarih"
            type="date"
            value={form.movementDate}
            onChange={(e) => setForm({ ...form, movementDate: e.target.value })}
            margin="dense"
            InputLabelProps={{ shrink: true }}
          />
          <TextField fullWidth label="Referans No" value={form.referenceNo} onChange={(e) => setForm({ ...form, referenceNo: e.target.value })} margin="dense" />
          <TextField fullWidth label="Not" value={form.note} onChange={(e) => setForm({ ...form, note: e.target.value })} margin="dense" multiline />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModalOpen(false)}>İptal</Button>
          <Button variant="contained" onClick={handleSave}>Kaydet</Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}
