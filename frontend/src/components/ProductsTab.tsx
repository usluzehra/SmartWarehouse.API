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
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Typography,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import EditIcon from '@mui/icons-material/Edit'
import DeleteIcon from '@mui/icons-material/Delete'
import InventoryIcon from '@mui/icons-material/Inventory'
import { get, post } from '../api'
import type { Product, PaginatedResult, ProductStockTotal, DashboardSummary } from '../types'

interface Props {
  companyId: string
  refresh?: number
  onRefresh: () => void
  onOpenStockMovement?: (productId: number) => void
}

export function ProductsTab({ companyId, refresh, onRefresh, onOpenStockMovement }: Props) {
  const [data, setData] = useState<PaginatedResult<Product> | null>(null)
  const [stockTotals, setStockTotals] = useState<ProductStockTotal[]>([])
  const [page, setPage] = useState(1)
  const [pageSize] = useState(25)
  const [search, setSearch] = useState('')
  const [loading, setLoading] = useState(false)
  const [modalOpen, setModalOpen] = useState(false)
  const [editItem, setEditItem] = useState<Product | null>(null)
  const [form, setForm] = useState({ name: '', productCode: '', description: '', unit: 'Adet' })
  const [deleteModal, setDeleteModal] = useState<Product | null>(null)

  const load = () => {
    if (!companyId) return
    setLoading(true)
    const params = new URLSearchParams({ page: String(page), pageSize: String(pageSize) })
    if (search) params.set('search', search)
    get<PaginatedResult<Product>>(`/Products/by-company/${companyId}?${params}`)
      .then(setData)
      .catch(() => setData(null))
      .finally(() => setLoading(false))
  }

  useEffect(() => {
    load()
  }, [companyId, page, search, pageSize])

  useEffect(() => {
    if (!companyId) return
    get<DashboardSummary>(`/Dashboard/summary?companyId=${encodeURIComponent(companyId)}`)
      .then((d) => setStockTotals(d.productStockTotals ?? []))
      .catch(() => setStockTotals([]))
  }, [companyId, data?.data, refresh])

  const getStockForProduct = (productId: number) =>
    stockTotals.find((s) => s.productId === productId)?.totalQuantity ?? 0

  const openAdd = () => {
    setEditItem(null)
    setForm({ name: '', productCode: '', description: '', unit: '' })
    setModalOpen(true)
  }

  const openEdit = (p: Product) => {
    setEditItem(p)
    setForm({ name: p.name, productCode: p.productCode, description: p.description || '', unit: p.unit })
    setModalOpen(true)
  }

  const handleSave = async () => {
    try {
      if (editItem) {
        await post('/Products/update', {
          id: editItem.id,
          companyId,
          name: form.name,
          productCode: form.productCode,
          description: form.description || null,
          unit: form.unit,
        })
      } else {
        await post('/Products/create', {
          companyId,
          name: form.name,
          productCode: form.productCode,
          description: form.description || null,
          unit: form.unit || 'Adet',
        })
      }
      setModalOpen(false)
      onRefresh()
      load()
    } catch (e: unknown) {
      alert((e as Error).message)
    }
  }

  const handleDelete = async () => {
    if (!deleteModal) return
    try {
      await post('/Products/delete', { id: deleteModal.id, companyId })
      setDeleteModal(null)
      onRefresh()
      load()
    } catch (e: unknown) {
      alert((e as Error).message)
    }
  }

  return (
    <Box>
      <Box sx={{ display: 'flex', gap: 2, mb: 2 }}>
        <TextField
          label="Ara"
          size="small"
          value={search}
          onChange={(e) => setSearch(e.target.value)}
          sx={{ minWidth: 250 }}
        />
        <Button variant="contained" startIcon={<AddIcon />} onClick={openAdd}>
          Ürün Ekle
        </Button>
      </Box>
      <TableContainer>
        <Table>
          <TableHead>
            <TableRow sx={{ bgcolor: 'primary.main' }}>
              <TableCell sx={{ color: 'white' }}>Ürün Kodu</TableCell>
              <TableCell sx={{ color: 'white' }}>Ad</TableCell>
              <TableCell sx={{ color: 'white' }}>Birim</TableCell>
              <TableCell sx={{ color: 'white' }} align="right">Toplam Stok</TableCell>
              <TableCell sx={{ color: 'white' }} align="right">İşlem</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {loading
              ? [...Array(5)].map((_, i) => (
                  <TableRow key={i}>
                    <TableCell colSpan={5}>Yükleniyor...</TableCell>
                  </TableRow>
                ))
              : (data?.data ?? []).map((row) => (
                  <TableRow key={row.id}>
                    <TableCell>{row.productCode}</TableCell>
                    <TableCell>{row.name}</TableCell>
                    <TableCell>{row.unit}</TableCell>
                    <TableCell align="right" sx={{ fontWeight: 600 }}>
                      {getStockForProduct(row.id)} {row.unit}
                    </TableCell>
                    <TableCell align="right">
                      {onOpenStockMovement && (
                        <IconButton
                          size="small"
                          color="primary"
                          title="Stok girişi / çıkışı"
                          onClick={() => onOpenStockMovement(row.id)}
                        >
                          <InventoryIcon />
                        </IconButton>
                      )}
                      <IconButton size="small" onClick={() => openEdit(row)}><EditIcon /></IconButton>
                      <IconButton size="small" color="error" onClick={() => setDeleteModal(row)}><DeleteIcon /></IconButton>
                    </TableCell>
                  </TableRow>
                ))}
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
        <DialogTitle>{editItem ? 'Ürün Düzenle' : 'Yeni Ürün'}</DialogTitle>
        <DialogContent>
          <TextField fullWidth label="Ad" value={form.name} onChange={(e) => setForm({ ...form, name: e.target.value })} margin="dense" />
          <TextField fullWidth label="Ürün Kodu" value={form.productCode} onChange={(e) => setForm({ ...form, productCode: e.target.value })} margin="dense" />
          <TextField fullWidth label="Açıklama" value={form.description} onChange={(e) => setForm({ ...form, description: e.target.value })} margin="dense" multiline />
          <TextField fullWidth label="Birim" placeholder="Adet" value={form.unit} onChange={(e) => setForm({ ...form, unit: e.target.value })} margin="dense" />
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setModalOpen(false)}>İptal</Button>
          <Button variant="contained" onClick={handleSave}>Kaydet</Button>
        </DialogActions>
      </Dialog>

      <Dialog open={!!deleteModal} onClose={() => setDeleteModal(null)}>
        <DialogTitle>Silme Onayı</DialogTitle>
        <DialogContent>
          <Typography>"{deleteModal?.name}" ürünü silinecek. Emin misiniz?</Typography>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setDeleteModal(null)}>İptal</Button>
          <Button color="error" variant="contained" onClick={handleDelete}>Sil</Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}
