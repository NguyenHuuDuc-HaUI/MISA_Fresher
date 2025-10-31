<template>
    <div class="sidebar d-flex flex-direction-column" id="sidebar">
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
                <li class="menu-item d-flex align-items-center" id="collapse-btn">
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
const setActive = (i) => {
    activeIndex.value = i
}
</script>
<style scoped>
.sidebar {
    width: 220px;
    background-color: #212121;
    border-right: 1px solid #212121;
    position: sticky;           /* stay fixed while only right content scrolls */
    padding: 16px 0 60px 0;
}
.sidebar.collapsed {
    max-width: 56px;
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
.sidebar.collapsed .menu-item {
    display: flex; /* center icon when collapsed */
    padding: 12px 0;
    justify-content: center;
    gap: 0; 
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
    transition: opacity 0.2s;
}
.sidebar.collapsed .menu-text {
    opacity: 0;
    width: 0;
    overflow: hidden;
    white-space: nowrap;
    display: none; 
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
.sidebar.collapsed .sidebar-bottom .menu-item {
    justify-content: center;
}
</style>