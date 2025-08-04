import { useEffect, useState } from "react";
import {
    Container,
    Typography,
    Select,
    MenuItem,
    FormControl,
    InputLabel,
    Button,
    Table,
    TableHead,
    TableRow,
    TableCell,
    TableBody,
    Box,
} from "@mui/material";
import axios from "axios";

interface Resource {
    id: number;
    name: string;
}

interface Unit {
    id: number;
    name: string;
}

interface Balance {
    resource: string;
    unit: string;
    quantity: number;
}

export default function BalancePage() {
    const [resources, setResources] = useState<Resource[]>([]);
    const [units, setUnits] = useState<Unit[]>([]);
    const [balances, setBalances] = useState<Balance[]>([]);
    const [selectedResource, setSelectedResource] = useState<number | "">("");
    const [selectedUnit, setSelectedUnit] = useState<number | "">("");

    useEffect(() => {
        axios.get("/api/resources").then((res) => setResources(res.data));
        axios.get("/api/units").then((res) => setUnits(res.data));
        axios.get("/api/balance").then((res) => setBalances(res.data));
    }, []);

    const handleFilter = () => {
        axios
            .get("/api/balance", {
                params: {
                    resourceId: selectedResource,
                    unitId: selectedUnit,
                },
            })
            .then((res) => setBalances(res.data));
    };

    return (
        <Container>
            <Typography variant="h4" gutterBottom>
                Баланс
            </Typography>
            <Box display="flex" gap={2} mb={2}>
                <FormControl sx={{ minWidth: 200 }}>
                    <InputLabel>Ресурс</InputLabel>
                    <Select
                        value={selectedResource}
                        onChange={(e) => setSelectedResource(e.target.value as number)}
                        label="Ресурс"
                    >
                        <MenuItem value="">
                            <em>Выберите</em>
                        </MenuItem>
                        {resources.map((r) => (
                            <MenuItem key={r.id} value={r.id}>
                                {r.name}
                            </MenuItem>
                        ))}
                    </Select>
                </FormControl>

                <FormControl sx={{ minWidth: 200 }}>
                    <InputLabel>Единица измерения</InputLabel>
                    <Select
                        value={selectedUnit}
                        onChange={(e) => setSelectedUnit(e.target.value as number)}
                        label="Единица измерения"
                    >
                        <MenuItem value="">
                            <em>Выберите</em>
                        </MenuItem>
                        {units.map((u) => (
                            <MenuItem key={u.id} value={u.id}>
                                {u.name}
                            </MenuItem>
                        ))}
                    </Select>
                </FormControl>

                <Button variant="contained" onClick={handleFilter}>
                    Применить
                </Button>
            </Box>

            <Table>
                <TableHead>
                    <TableRow>
                        <TableCell>Ресурс</TableCell>
                        <TableCell>Единица измерения</TableCell>
                        <TableCell>Количество</TableCell>
                    </TableRow>
                </TableHead>
                <TableBody>
                    {balances.map((b, idx) => (
                        <TableRow key={idx}>
                            <TableCell>{b.resource}</TableCell>
                            <TableCell>{b.unit}</TableCell>
                            <TableCell>{b.quantity}</TableCell>
                        </TableRow>
                    ))}
                </TableBody>
            </Table>
        </Container>
    );
}
