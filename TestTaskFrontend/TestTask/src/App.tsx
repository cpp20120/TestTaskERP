import {Drawer, List, ListItem, ListItemText, Toolbar, AppBar, Typography, Box } from '@mui/material';
import { Routes, Route, useNavigate } from 'react-router-dom';
import BalancePage from './pages/BalancePage';

const drawerWidth = 240;

export default function App() {
    const navigate = useNavigate();

    return (
        <Box sx={{ display: 'flex' }}>
            <AppBar position="fixed" sx={{ zIndex: 1201 }}>
                <Toolbar>
                    <Typography variant="h6" noWrap component="div">
                        Warehouse UI
                    </Typography>
                </Toolbar>
            </AppBar>

            <Drawer
                variant="permanent"
                sx={{
                    width: drawerWidth,
                    flexShrink: 0,
                    [`& .MuiDrawer-paper`]: { width: drawerWidth, boxSizing: 'border-box' },
                }}
            >
                <Toolbar />
                <List>
                    {['Баланс', 'Поступления', 'Отгрузки', 'Клиенты', 'Ресурсы', 'Ед. Измерения'].map((text) => (
                        <ListItem
                            key={text}
                            component="div" // или "button" — если хочешь семантику
                            onClick={() => navigate(`/${text.toLowerCase()}`)}
                        >
                            <ListItemText primary={text} />
                        </ListItem>

                    ))}
                </List>
            </Drawer>

            <Box component="main" sx={{ flexGrow: 1, p: 3 }}>
                <Toolbar />
                <Routes>
                    <Route path="/balance" element={<BalancePage />} />
                    {/* остальные роуты потом */}
                </Routes>
            </Box>
        </Box>
    );
}
