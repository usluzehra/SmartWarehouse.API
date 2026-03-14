import { useState, useEffect } from 'react'
import { Box, Card, CardContent, Typography, Skeleton } from '@mui/material'
import Grid from '@mui/material/Grid2'
import Inventory2Icon from '@mui/icons-material/Inventory2'
import WarehouseIcon from '@mui/icons-material/Warehouse'
import GridViewIcon from '@mui/icons-material/GridView'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'
import TrendingDownIcon from '@mui/icons-material/TrendingDown'
import LocationOnIcon from '@mui/icons-material/LocationOn'
import { get } from '../api'
import type { DashboardSummary } from '../types'

interface Props {
  companyId: string
  refresh: number
}

const cards = [
  { key: 'totalProducts', label: 'Toplam Ürün', icon: Inventory2Icon, color: '#1976d2' },
  { key: 'totalWarehouses', label: 'Depo', icon: WarehouseIcon, color: '#1565c0' },
  { key: 'totalShelves', label: 'Raf / Bölge', icon: GridViewIcon, color: '#0d47a1' },
  { key: 'totalStockEntries', label: 'Toplam Giriş', icon: TrendingUpIcon, color: '#2e7d32' },
  { key: 'totalStockExits', label: 'Toplam Çıkış', icon: TrendingDownIcon, color: '#c62828' },
  { key: 'stockLocationsCount', label: 'Stok Konumu', icon: LocationOnIcon, color: '#0288d1' },
]

export function SummaryCards({ companyId, refresh }: Props) {
  const [data, setData] = useState<DashboardSummary | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    if (!companyId) return
    setLoading(true)
    get<DashboardSummary>(`/Dashboard/summary?companyId=${encodeURIComponent(companyId)}`)
      .then((d) => setData(d || null))
      .catch(() => setData(null))
      .finally(() => setLoading(false))
  }, [companyId, refresh])

  return (
    <Grid container spacing={2} sx={{ mt: 0 }}>
      {cards.map((c) => {
        const Icon = c.icon
        const value = data ? (data as unknown as Record<string, number>)[c.key] ?? 0 : 0
        return (
          <Grid size={{ xs: 12, sm: 6, md: 4, lg: 2 }} key={c.key}>
            <Card sx={{ bgcolor: 'white', borderLeft: 4, borderColor: c.color }}>
              <CardContent>
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, mb: 1 }}>
                  <Icon sx={{ color: c.color, fontSize: 28 }} />
                  <Typography variant="body2" color="text.secondary">
                    {c.label}
                  </Typography>
                </Box>
                {loading ? (
                  <Skeleton width={60} height={36} />
                ) : (
                  <Typography variant="h5" fontWeight={700} color="primary">
                    {value}
                  </Typography>
                )}
              </CardContent>
            </Card>
          </Grid>
        )
      })}
    </Grid>
  )
}
