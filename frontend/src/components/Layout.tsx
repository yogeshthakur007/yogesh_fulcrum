import { ReactNode } from 'react';
import {
  AppBar,
  Badge,
  Box,
  Button,
  Container,
  Stack,
  Toolbar,
  Typography,
} from '@mui/material';
import FavoriteIcon from '@mui/icons-material/Favorite';
import RestaurantMenuIcon from '@mui/icons-material/RestaurantMenu';
import { Link as RouterLink, useLocation } from 'react-router-dom';

interface LayoutProps {
  children: ReactNode;
  favoriteCount: number;
}

export function Layout({ children, favoriteCount }: LayoutProps) {
  const { pathname } = useLocation();
  const isBrowse = pathname === '/' || pathname.startsWith('/recipes');
  const isFavorites = pathname === '/favorites';

  return (
    <Box sx={{ minHeight: '100vh', display: 'flex', flexDirection: 'column', bgcolor: 'background.default' }}>
      <AppBar
        position="sticky"
        elevation={0}
        sx={{
          bgcolor: 'rgba(250, 247, 242, 0.9)',
          backdropFilter: 'blur(12px)',
          borderBottom: '1px solid',
          borderColor: 'divider',
          color: 'text.primary',
        }}
      >
        <Container maxWidth="lg">
          <Toolbar disableGutters sx={{ justifyContent: 'space-between', py: 0.75 }}>
            <Stack
              direction="row"
              spacing={1.25}
              alignItems="center"
              component={RouterLink}
              to="/"
              sx={{ textDecoration: 'none', color: 'inherit' }}
            >
              <Box
                sx={{
                  width: 38,
                  height: 38,
                  borderRadius: 2.5,
                  bgcolor: 'primary.main',
                  color: 'primary.contrastText',
                  display: 'grid',
                  placeItems: 'center',
                }}
              >
                <RestaurantMenuIcon fontSize="small" />
              </Box>
              <Box>
                <Typography
                  variant="h6"
                  sx={{ fontFamily: '"Fraunces", Georgia, serif', lineHeight: 1.05, fontSize: '1.25rem' }}
                >
                  FulcrumEats
                </Typography>
                <Typography variant="caption" color="text.secondary" sx={{ display: 'block', lineHeight: 1.1 }}>
                  Recipe Discovery
                </Typography>
              </Box>
            </Stack>

            <Stack direction="row" spacing={1} alignItems="center">
              <Button
                component={RouterLink}
                to="/"
                variant={isBrowse ? 'contained' : 'text'}
                color={isBrowse ? 'primary' : 'inherit'}
                size="small"
              >
                Browse
              </Button>
              <Button
                component={RouterLink}
                to="/favorites"
                variant={isFavorites ? 'contained' : 'text'}
                color={isFavorites ? 'primary' : 'inherit'}
                size="small"
                startIcon={
                  <Badge badgeContent={favoriteCount} color="secondary" max={99}>
                    <FavoriteIcon fontSize="small" />
                  </Badge>
                }
                sx={{ '& .MuiButton-startIcon': { mr: 1.25 } }}
              >
                Favorites
              </Button>
            </Stack>
          </Toolbar>
        </Container>
      </AppBar>

      <Container maxWidth="lg" component="main" sx={{ flex: 1, py: { xs: 3, md: 5 } }}>
        {children}
      </Container>

      <Box
        component="footer"
        sx={{
          borderTop: '1px solid',
          borderColor: 'divider',
          py: 3,
          mt: 'auto',
          bgcolor: 'background.paper',
        }}
      >
        <Container maxWidth="lg">
          <Stack
            direction={{ xs: 'column', sm: 'row' }}
            justifyContent="space-between"
            alignItems={{ xs: 'flex-start', sm: 'center' }}
            spacing={1}
          >
            <Typography variant="body2" color="text.secondary">
              © 2026 FulcrumEats · Discover, cook, and save recipes you&apos;ll love.
            </Typography>
            <Typography variant="caption" color="text.secondary">
              Explore cuisines from around the world and build your personal recipe box
            </Typography>
          </Stack>
        </Container>
      </Box>
    </Box>
  );
}
