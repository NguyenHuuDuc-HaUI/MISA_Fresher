<template>
    <div class="sidebar d-flex flex-direction-column" id="sidebar" :class="{ collapsed }">
        <ul class="menu flex1">
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-house"></i>
                <span class="menu-text">Tổng quan</span>
            </li>
            <li class="menu-item d-flex align-items-center" :class="{ active: activeIndex === 1 }" @click="setActive(1)">
                <i class="icon icon-composition"></i>
                <span class="menu-text">Thành phần lương</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-template"></i>
                <span class="menu-text">Mẫu bảng lương</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-data"></i>
                <span class="menu-text">Dữ liệu tính lương</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-calculator"></i>
                <span class="menu-text">Tính lương</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-payment"></i>
                <span class="menu-text">Chi trả</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-report"></i>
                <span class="menu-text">Báo cáo</span>
            </li>
            <li class="menu-item d-flex align-items-center">
                <i class="icon icon-setting"></i>
                <span class="menu-text">Thiết lập</span>
            </li>
        </ul>
        <div class="sidebar-bottom">
            <ul class="menu">
                <li class="menu-item d-flex align-items-center" id="collapse-btn" @click="toggleCollapse" :title="collapsed ? 'Mở rộng' : 'Thu gọn'">
                    <i class="icon icon-sidebar-zoom"></i>
                    <span class="menu-text">Thu gọn</span>
                </li>
            </ul>
        </div>
    </div>
</template>
<script setup>
import { ref } from 'vue'
const activeIndex = ref(1)
const collapsed = ref(false)
const setActive = (i) => {
    activeIndex.value = i
}
const toggleCollapse = () => {
    collapsed.value = !collapsed.value
}
</script>
<style scoped>
.sidebar {
    width: 220px;
    background-color: #212121;
    border-right: 1px solid #212121;
    position: sticky;           /* stay fixed while only right content scrolls */
    padding: 16px 0 60px 0;
    transition: width 0.2s ease;
    overflow: hidden; /* ensure content doesn't overflow during animation */
}
.sidebar.collapsed {
    width: 60px; /* requirement: max-width 60px -> use width for smooth transition */
}
.menu {
    list-style: none;
    padding: 0;
    margin: 0;
}
.menu-item {
    position: relative;
    margin: 8px 0px;
    display: grid; /* use grid to align icons/text consistently */
    grid-template-columns: 24px 1fr; /* fixed icon column */
    align-items: center;
    padding: 8px 16px;
    color: #FFFFFF;
    cursor: pointer;
    gap: 10px; /* column-gap for grid */
    border-radius: 6px;
    transition: background 0.2s, color 0.2s;
}
/* Keep grid layout in collapsed state so icons maintain left alignment */
.sidebar.collapsed .menu-item {
    grid-template-columns: 24px 0; 
    padding: 8px 16px; 
    gap: 0;
    /* justify-content: center;  */
    justify-items: center;      
}
.menu-item:hover::before {
    content: "";
    position: absolute;
    inset: 0 8px; /* 8px gap from both sides */
    background-color: #02b936;
    border-radius: 6px;
    z-index: 0;
}
.menu-item.active::before  {
    content: "";
    position: absolute;
    inset: 0 8px;
    background-color: #34B057;
    border-radius: 6px;
    z-index: 0;
}
.menu-item:hover,
.menu-item.active {
    color: #FFFFFF;
}
/* keep content above the pseudo background */
.menu-item i,
.menu-item .menu-text {
    position: relative;
    z-index: 1;
}
.menu-text {
    display: inline-block; /* allows width animation */
    white-space: nowrap;   /* never wrap to next line */
    overflow: hidden;      /* hide overflow cleanly */
    max-width: 100%;       /* default full width */
    transition: max-width 0.2s ease, opacity 0.2s ease; /* smooth collapse/expand */
}
.sidebar.collapsed .menu-text {
    opacity: 0;
    max-width: 0;          /* collapse horizontally without reflow */
    pointer-events: none;  /* ignore pointer when hidden */
}
.sidebar-bottom {
    position: absolute;
    bottom: 16px;
    text-align: left;
    left: 0;
    width: 100%;
}
.menu-item, .menu-text {
    transition: all 0.2s ease;
}
/* sidebar bottom item follows same grid behavior; no special centering needed */
</style>